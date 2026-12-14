using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.session;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.services
{
    // The lapse engine for one tenant: finds late payments, raises notices for the Admin, and settles notices when a
    // payment comes in. It is used by the daily background job and by the Payments and Notifications controllers.
    // Nothing is paused or ended here without the Admin approving it (the Notifications controller does that).
    // The session is only needed for the Admin's actions; the daily check runs without one.
    public class LapseService
    {
        private readonly TenantCrmDbContext _ctx;
        private readonly UserSession? _session;

        // The overdue-payment notices. Void-request notices (VoidRequested, VoidApproved, VoidRejected) belong to the Payments controller.
        public static readonly NotificationType[] LapseTypes = { NotificationType.PaymentReminder, NotificationType.PausePending, NotificationType.TerminatePending };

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

        // What a retainer should pay each month: the tier fee minus the promotion, if it has one
        public static decimal Expected(Retainer r)
        {
            decimal fee = r.Tier?.MonthlyFee ?? 0;
            decimal percent = r.Promotion?.PercentOff ?? 0;
            return Math.Round(fee * (1 - percent / 100m), 2);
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

        public List<OverdueCalculator.Item> FindOverdue(int? branchId, int? retainerId)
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

        // =============== helpers ===============
        public void Close(Notification n, NotificationStatus status)
        {
            n.Status = status;
            n.IsRead = true;
            n.ResolvedAt = DateTime.UtcNow;
            if (status == NotificationStatus.Approved || status == NotificationStatus.Dismissed) n.ResolvedById = _session?.EmployeeId;
            Touch(n);
        }

        public static void Touch(SyncEntity e)
        {
            e.UpdatedAt = DateTime.UtcNow;
            e.IsSynced = false;
        }
    }
}