using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.services
{
    // The lapse policy for one tenant: finds late payments, raises notices for the Admin, and carries out the
    // Admin's decisions (pause work, end the contract). Nothing is paused or ended without the Admin approving it.
    // The session is only needed for the Admin's actions; the daily check runs without one.
    public class LapseService
    {
        private readonly TenantCrmDbContext _ctx;
        private readonly UserSession? _session;

        // The overdue-payment notices. Void-request notices (VoidRequested, VoidApproved, VoidRejected) belong to PaymentService.
        private static readonly NotificationType[] LapseTypes = { NotificationType.PaymentReminder, NotificationType.PausePending, NotificationType.TerminatePending };

        public LapseService(TenantCrmDbContext ctx, UserSession? session = null)
        {
            _ctx = ctx;
            _session = session;
        }

        // =============== the policy ===============
        public PaymentPolicy GetPolicy()
        {
            return _ctx.PaymentPolicies.AsNoTracking().OrderByDescending(p => p.UpdatedAt).FirstOrDefault() ?? new PaymentPolicy();
        }

        public static string StageOf(int days, PaymentPolicy p)
        {
            if (days >= p.TerminateAfterDays) return "Terminate";
            if (days >= p.PauseAfterDays) return "Pause";
            if (days >= p.ReminderAfterDays) return "Reminder";
            return "None";
        }

        // =============== finding late payments ===============
        // Active retainers, plus the ones paused because of lateness (they still owe, and can resume by paying)
        private IQueryable<Retainer> Eligible()
        {
            return _ctx.Retainers
                .AsNoTracking()
                .Include(r => r.Customer)
                .Include(r => r.Tier)
                .Include(r => r.Promotion)
                .Where(r => !r.IsArchived && r.Customer != null && !r.Customer.IsArchived
                    && (r.Status == RetainerStatus.Active
                        || (r.Status == RetainerStatus.Paused
                            && _ctx.Notifications.Any(n => n.RetainerId == r.RetainerId
                                                        && n.Type == NotificationType.PausePending
                                                        && n.Status == NotificationStatus.Approved))));
        }

        private List<OverdueCalculator.Item> FindOverdue(int? branchId, int? retainerId)
        {
            IQueryable<Retainer> q = Eligible();
            if (branchId != null) q = q.Where(r => r.Customer!.BranchId == branchId);
            if (retainerId != null) q = q.Where(r => r.RetainerId == retainerId);

            DateTime today = DateTime.Today;
            DateTime earliest = new DateTime(today.Year, today.Month, 1).AddMonths(-OverdueCalculator.LookbackMonths);

            var paid = _ctx.Payments
                .AsNoTracking()
                .Where(p => p.Status != PaymentStatus.Voided && p.ForMonth >= earliest && p.Retainer != null)
                .Select(p => new { p.Retainer!.CustomerId, p.ForMonth })
                .ToList()
                .Select(x => (x.CustomerId, x.ForMonth))
                .ToHashSet();

            return OverdueCalculator.Find(q.ToList(), paid, today);
        }

        public List<OverdueDto> Overdue(int? branchId)
        {
            PaymentPolicy policy = GetPolicy();
            return FindOverdue(branchId, null)
                .Select(i => new OverdueDto
                {
                    CustomerId = i.Retainer.CustomerId,
                    CustomerName = i.Retainer.Customer?.Name ?? "",
                    RetainerId = i.Retainer.RetainerId,
                    ForMonth = i.ForMonth,
                    Amount = Expected(i.Retainer),
                    DaysOverdue = i.DaysOverdue,
                    Stage = StageOf(i.DaysOverdue, policy),
                    IsLapsePaused = i.Retainer.Status == RetainerStatus.Paused
                })
                .OrderByDescending(o => o.DaysOverdue)
                .ToList();
        }

        private static decimal Expected(Retainer r)
        {
            decimal fee = r.Tier?.MonthlyFee ?? 0;
            decimal percent = r.Promotion?.PercentOff ?? 0;
            return Math.Round(fee * (1 - percent / 100m), 2);
        }

        // =============== the daily check ===============
        // Raises a notice when a payment crosses a step of the policy. It never pauses or ends anything by itself.
        // Returns how many new notices were raised.
        public int Check()
        {
            PaymentPolicy policy = GetPolicy();
            var items = FindOverdue(null, null);

            DateTime earliest = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-OverdueCalculator.LookbackMonths);
            var notes = _ctx.Notifications.Where(n => n.ForMonth >= earliest && LapseTypes.Contains(n.Type)).ToList();
            int created = 0;

            foreach (var item in items)
            {
                Retainer r = item.Retainer;
                string stage = StageOf(item.DaysOverdue, policy);
                if (stage == "None") continue;

                bool paused = r.Status == RetainerStatus.Paused;
                NotificationType type = stage == "Terminate" ? NotificationType.TerminatePending
                                      : stage == "Pause" ? NotificationType.PausePending
                                      : NotificationType.PaymentReminder;

                // a retainer that is already paused only ever needs the termination notice
                if (paused && type != NotificationType.TerminatePending) continue;

                if (notes.Any(n => n.RetainerId == r.RetainerId && n.ForMonth == item.ForMonth && n.Type == type)) continue;

                // a more serious notice replaces the lower ones that are still waiting
                foreach (var old in notes.Where(n => n.RetainerId == r.RetainerId && n.ForMonth == item.ForMonth
                                                  && n.Status == NotificationStatus.Open && n.Type < type))
                    Close(old, NotificationStatus.Resolved);

                var note = new Notification
                {
                    Type = type,
                    CustomerId = r.CustomerId,
                    RetainerId = r.RetainerId,
                    ForMonth = item.ForMonth,
                    DaysOverdue = item.DaysOverdue,
                    Message = MessageFor(type, r.Customer?.Name ?? "A customer", item, Expected(r))
                };
                _ctx.Notifications.Add(note);
                notes.Add(note);
                created++;
            }

            SettleStale(notes, items);
            _ctx.SaveChanges();
            return created;
        }

        private static string MessageFor(NotificationType type, string customer, OverdueCalculator.Item item, decimal amount)
        {
            string what = customer + "'s payment for " + item.ForMonth.ToString("MMMM yyyy") + " (PHP " + amount.ToString("N2") + ") is "
                        + item.DaysOverdue + (item.DaysOverdue == 1 ? " day" : " days") + " overdue.";
            if (type == NotificationType.PausePending) return what + " Pause their work until it is paid?";
            if (type == NotificationType.TerminatePending) return what + " Consider ending their contract. The unpaid amount stays on record.";
            return what + " Consider sending a reminder.";
        }

        // Notices that no longer apply: the payment came in, or the retainer is no longer in play
        private void SettleStale(List<Notification> notes, List<OverdueCalculator.Item> items)
        {
            foreach (var n in notes.Where(x => x.Status == NotificationStatus.Open))
                if (!items.Any(i => i.Retainer.RetainerId == n.RetainerId && i.ForMonth == n.ForMonth))
                    Close(n, NotificationStatus.Resolved);
        }

        // =============== paying again ===============
        public bool IsLapsePaused(int retainerId)
        {
            return _ctx.Notifications.Any(n => n.RetainerId == retainerId
                                            && n.Type == NotificationType.PausePending
                                            && n.Status == NotificationStatus.Approved)
                && _ctx.Retainers.Any(r => r.RetainerId == retainerId && r.Status == RetainerStatus.Paused);
        }

        // Paused for lateness: still listed in the payment dropdown so the payment can be recorded
        public List<Retainer> LapsePausedRetainers(int? branchId)
        {
            IQueryable<Retainer> q = Eligible().Where(r => r.Status == RetainerStatus.Paused);
            if (branchId != null) q = q.Where(r => r.Customer!.BranchId == branchId);
            return q.ToList();
        }

        // Called after a payment is recorded: resume a retainer that was paused for lateness once it is no longer
        // late enough to warrant a pause, and close the notices the payment settled.
        public void AfterPayment(int retainerId)
        {
            var retainer = _ctx.Retainers.Include(r => r.Customer).FirstOrDefault(r => r.RetainerId == retainerId);
            if (retainer == null) return;

            PaymentPolicy policy = GetPolicy();
            var item = FindOverdue(null, retainerId).FirstOrDefault();

            if (IsLapsePaused(retainerId) && (item == null || item.DaysOverdue < policy.PauseAfterDays))
            {
                retainer.Status = RetainerStatus.Active;
                Touch(retainer);
                if (retainer.Customer != null && retainer.Customer.Status == CustomerStatus.Paused)
                {
                    retainer.Customer.Status = CustomerStatus.Active;
                    Touch(retainer.Customer);
                }
                foreach (var n in _ctx.Notifications.Where(n => n.RetainerId == retainerId && n.Type == NotificationType.PausePending
                                                             && n.Status == NotificationStatus.Approved).ToList())
                    Close(n, NotificationStatus.Resolved);
            }

            foreach (var n in _ctx.Notifications.Where(n => n.RetainerId == retainerId && n.Status == NotificationStatus.Open && LapseTypes.Contains(n.Type)).ToList())
                if (item == null || n.ForMonth != item.ForMonth)
                    Close(n, NotificationStatus.Resolved);

            _ctx.SaveChanges();
        }

        // =============== the Admin's notices ===============
        // The notices meant for the person asking: a Manager sees the ones addressed to them, the Admin the rest
        private IQueryable<Notification> Mine(IQueryable<Notification> q)
        {
            if (_session != null && _session.Role == Role.Manager)
            {
                int me = _session.EmployeeId;
                return q.Where(n => n.RecipientId == me);
            }
            return q.Where(n => n.RecipientId == null);
        }

        public List<NotificationDto> List(bool openOnly, int? branchId)
        {
            IQueryable<Notification> q = Mine(_ctx.Notifications.AsNoTracking().Include(n => n.Customer).Include(n => n.ResolvedBy));
            if (openOnly) q = q.Where(n => n.Status == NotificationStatus.Open);
            if (branchId != null && !(_session != null && _session.Role == Role.Manager))
                q = q.Where(n => n.Customer != null && n.Customer.BranchId == branchId);

            return q.OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.NotificationId).Take(300).ToList()
                .Select(n => new NotificationDto
                {
                    NotificationId = n.NotificationId,
                    Type = n.Type,
                    Status = n.Status,
                    CustomerId = n.CustomerId,
                    CustomerName = n.Customer?.Name ?? "",
                    RetainerId = n.RetainerId,
                    PaymentId = n.PaymentId,
                    ForMonth = n.ForMonth,
                    DaysOverdue = n.DaysOverdue,
                    Message = n.Message,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt,
                    ResolvedByName = n.ResolvedBy?.FullName,
                    ResolvedAt = n.ResolvedAt
                })
                .ToList();
        }

        public int UnreadCount()
        {
            return Mine(_ctx.Notifications).Count(n => n.Status == NotificationStatus.Open && !n.IsRead);
        }

        public void MarkAllRead()
        {
            foreach (var n in Mine(_ctx.Notifications).Where(n => !n.IsRead).ToList())
            {
                n.IsRead = true;
                Touch(n);
            }
            _ctx.SaveChanges();
        }

        // false = not found. Problems go to errors.
        public bool Dismiss(int id, List<string> errors)
        {
            var n = Mine(_ctx.Notifications).FirstOrDefault(x => x.NotificationId == id);
            if (n == null) return false;
            if (n.Status != NotificationStatus.Open) { errors.Add("This notice was already handled."); return true; }
            if (n.Type == NotificationType.VoidRequested) { errors.Add("Approve or reject this void request instead."); return true; }

            Close(n, NotificationStatus.Dismissed);
            _ctx.SaveChanges();
            return true;
        }

        public bool Approve(int id, List<string> errors)
        {
            var n = Mine(_ctx.Notifications).FirstOrDefault(x => x.NotificationId == id);
            if (n == null) return false;

            if (n.Status != NotificationStatus.Open) { errors.Add("This notice was already handled."); return true; }
            if (!LapseTypes.Contains(n.Type) || n.Type == NotificationType.PaymentReminder) { errors.Add("This notice can only be dismissed."); return true; }

            // The payment may have come in since the notice was raised
            var item = FindOverdue(null, n.RetainerId).FirstOrDefault();
            if (item == null || item.ForMonth != n.ForMonth)
            {
                Close(n, NotificationStatus.Resolved);
                _ctx.SaveChanges();
                errors.Add("That payment has been received since this notice was raised. Nothing was changed.");
                return true;
            }

            var retainer = _ctx.Retainers.First(r => r.RetainerId == n.RetainerId);
            var customer = _ctx.Customers.First(c => c.CustomerId == n.CustomerId);

            if (n.Type == NotificationType.PausePending)
            {
                if (retainer.Status != RetainerStatus.Active) { errors.Add("The retainer is not Active."); return true; }

                retainer.Status = RetainerStatus.Paused;
                Touch(retainer);
                if (customer.Status == CustomerStatus.Active)
                {
                    customer.Status = CustomerStatus.Paused;
                    Touch(customer);
                }
            }
            else
            {
                // End the agreement: contract Terminated, retainers Cancelled, customer Churned. Payments owed stay on record.
                foreach (var c in _ctx.Contracts.Where(c => c.CustomerId == customer.CustomerId && c.Status == ContractStatus.Active).ToList())
                {
                    c.Status = ContractStatus.Terminated;
                    Touch(c);
                }
                foreach (var r in _ctx.Retainers.Where(r => r.CustomerId == customer.CustomerId && r.Status != RetainerStatus.Cancelled).ToList())
                {
                    r.Status = RetainerStatus.Cancelled;
                    Touch(r);
                }
                customer.Status = CustomerStatus.Churned;
                Touch(customer);

                // pause notices for the same customer have nothing left to decide
                foreach (var other in _ctx.Notifications.Where(x => x.CustomerId == customer.CustomerId && x.Status == NotificationStatus.Open && x.NotificationId != n.NotificationId && LapseTypes.Contains(x.Type)).ToList())
                    Close(other, NotificationStatus.Resolved);
            }

            Close(n, NotificationStatus.Approved);
            _ctx.SaveChanges();
            return true;
        }

        // =============== helpers ===============
        private void Close(Notification n, NotificationStatus status)
        {
            n.Status = status;
            n.IsRead = true;
            n.ResolvedAt = DateTime.UtcNow;
            if (status == NotificationStatus.Approved || status == NotificationStatus.Dismissed) n.ResolvedById = _session?.EmployeeId;
            Touch(n);
        }

        private static void Touch(SyncEntity e)
        {
            e.UpdatedAt = DateTime.UtcNow;
            e.IsSynced = false;
        }
    }
}