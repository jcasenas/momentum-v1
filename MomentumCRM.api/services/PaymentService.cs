using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.services
{
    // Payments for the logged-in user's tenant. Admin sees every branch; Managers only their own branch.
    public class PaymentService
    {
        private readonly UserSession _session;
        private readonly TenantCrmDbContext _ctx;
        private readonly PaymentRepository _repo;
        private readonly LapseService _lapse;

        public PaymentService(TenantCrmDbContext ctx, UserSession session)
        {
            _session = session;
            _ctx = ctx;
            _repo = new PaymentRepository(ctx);
            _lapse = new LapseService(ctx, session);
        }

        private int? EffectiveBranch(int? requestedBranchId)
        {
            return _session.Role == Role.Admin ? requestedBranchId : _session.BranchId;
        }

        private bool InScope(Customer? c)
        {
            return c != null && (_session.Role == Role.Admin || c.BranchId == _session.BranchId);
        }

        // What a retainer should pay each month: the tier fee minus the promotion, if it has one
        private static decimal Expected(Retainer r)
        {
            decimal fee = r.Tier?.MonthlyFee ?? 0;
            decimal percent = r.Promotion?.PercentOff ?? 0;
            return Math.Round(fee * (1 - percent / 100m), 2);
        }

        // =============== the ledger ===============
        public PaymentLedgerDto Ledger(int? branchId)
        {
            int? branch = EffectiveBranch(branchId);
            DateTime today = DateTime.Today;
            var thisMonth = new DateTime(today.Year, today.Month, 1);

            var saved = _repo.GetPayments(branch);
            var rows = saved.Select(ToDto).ToList();

            // Pending: Active retainers that have no payment recorded for this month yet
            var paidIds = saved
                .Where(p => p.ForMonth == thisMonth && p.Status == PaymentStatus.Paid)
                .Select(p => p.RetainerId)
                .ToHashSet();

            var pending = _repo.GetActiveRetainers(branch)
                .Where(r => r.StartDate.Date < thisMonth.AddMonths(1) && !paidIds.Contains(r.RetainerId))
                .Select(r => new PaymentDto
                {
                    PaymentId = 0,
                    RetainerId = r.RetainerId,
                    CustomerId = r.CustomerId,
                    CustomerName = r.Customer?.Name ?? "",
                    TierName = r.Tier?.Name ?? "",
                    ForMonth = thisMonth,
                    Amount = Expected(r),
                    Status = PaymentStatus.Pending
                })
                .ToList();

            rows.AddRange(pending);

            return new PaymentLedgerDto
            {
                // newest month first, and within a month Pending first, then the latest paid
                Payments = rows
                    .OrderByDescending(p => p.ForMonth)
                    .ThenBy(p => p.Status == PaymentStatus.Pending ? 0 : 1)
                    .ThenByDescending(p => p.PaidDate)
                    .ToList(),
                CollectedThisMonth = saved
                    .Where(p => p.ForMonth == thisMonth && p.Status == PaymentStatus.Paid)
                    .Sum(p => p.Amount),
                AwaitingPayment = pending.Sum(p => p.Amount),
                LastRecorded = saved
                    .Where(p => p.Status == PaymentStatus.Paid)
                    .Select(p => (DateTime?)p.PaidDate)
                    .Max()
            };
        }

        // Active retainers for the Record payment dropdown
        public List<RetainerOptionDto> RetainerOptions()
        {
            // Active retainers, plus the ones paused because a payment is overdue (paying is how they resume)
            return _repo.GetActiveRetainers(EffectiveBranch(null))
                .Concat(_lapse.LapsePausedRetainers(EffectiveBranch(null)))
                .Select(r => new RetainerOptionDto
                {
                    Id = r.RetainerId,
                    CustomerName = r.Customer?.Name ?? "",
                    TierName = r.Tier?.Name ?? "",
                    ExpectedAmount = Expected(r)
                })
                .ToList();
        }

        // =============== record and void ===============
        // Returns the new payment id, or null with the problems in errors
        public int? Record(PaymentDto dto, List<string> errors)
        {
            errors.AddRange(PaymentRules.Validate(dto, DateTime.Today));
            if (errors.Count > 0) return null;

            var forMonth = new DateTime(dto.ForMonth.Year, dto.ForMonth.Month, 1);

            var retainer = _repo.FindRetainer(dto.RetainerId);
            if (retainer == null || !InScope(retainer.Customer))
                errors.Add("Select a valid retainer.");
            else if (retainer.IsArchived || (retainer.Status != RetainerStatus.Active && !_lapse.IsLapsePaused(retainer.RetainerId)))
                errors.Add("Only an Active retainer, or one paused for an overdue payment, can receive payments.");
            else if (forMonth < new DateTime(retainer.StartDate.Year, retainer.StartDate.Month, 1))
                errors.Add("That month is before the retainer started.");
            else if (_repo.PaymentExists(dto.RetainerId, forMonth))
                errors.Add("A payment for this retainer and month is already recorded. Void it first to record it again.");
            else if (_repo.CustomerPaymentExists(retainer.CustomerId, forMonth))
                errors.Add("This customer already has a payment recorded for that month on another retainer. Void it first to record it again.");

            if (errors.Count > 0) return null;

            try
            {
                int newId = _repo.Add(new Payment
                {
                    RetainerId = dto.RetainerId,
                    ForMonth = forMonth,
                    Amount = dto.Amount,
                    PaidDate = dto.PaidDate!.Value.Date,
                    RecordedById = _session.EmployeeId,      // from the token, never from the screen
                    Status = PaymentStatus.Paid
                });

                // May resume a retainer that was paused for lateness, and closes the notices this payment settles
                _lapse.AfterPayment(dto.RetainerId);
                return newId;
            }
            catch (DbUpdateException)
            {
                // Two requests at once: the unique index (one payment per retainer per month) stopped the second one
                if (_repo.PaymentExists(dto.RetainerId, forMonth))
                {
                    errors.Add("A payment for this retainer and month is already recorded. Void it first to record it again.");
                    return null;
                }
                throw;
            }
        }

        // =============== voiding ===============
        // An Admin voids at once, with a reason, and is recorded as the one who did it.
        // A Manager can only ask (RequestVoid): the Admin then approves or rejects.
        // All four return false when the payment is not found (or is in another branch); problems go to errors.
        public bool Void(int paymentId, string? reason, List<string> errors)
        {
            var p = _repo.FindPayment(paymentId);
            if (p == null || !InScope(p.Retainer?.Customer)) return false;

            if (p.Status != PaymentStatus.Paid) { errors.Add("Only a paid payment can be voided."); return true; }
            if (HasRequest(p)) { errors.Add("A Manager has asked to void this payment. Approve or reject that request instead."); return true; }

            string? clean = CleanReason(reason, errors);
            if (clean == null) return true;

            DoVoid(p, clean);
            _repo.Save();
            return true;
        }

        public bool RequestVoid(int paymentId, string? reason, List<string> errors)
        {
            var p = _repo.FindPayment(paymentId);
            if (p == null || !InScope(p.Retainer?.Customer)) return false;

            if (p.Status != PaymentStatus.Paid) { errors.Add("Only a paid payment can be voided."); return true; }
            if (HasRequest(p)) { errors.Add("A void request for this payment is already waiting for the Admin."); return true; }

            string? clean = CleanReason(reason, errors);
            if (clean == null) return true;

            p.VoidRequestedById = _session.EmployeeId;
            p.VoidRequestedAt = DateTime.UtcNow;
            p.VoidRequestReason = clean;
            Touch(p);

            string who = NameOf(_session.EmployeeId) ?? "A Manager";
            AddNotice(NotificationType.VoidRequested, p, null,
                      who + " asked to void " + Describe(p) + ". Reason: " + Short(clean));
            _repo.Save();
            return true;
        }

        public bool ApproveVoid(int paymentId, List<string> errors)
        {
            var p = _repo.FindPayment(paymentId);
            if (p == null || !InScope(p.Retainer?.Customer)) return false;

            if (!HasRequest(p)) { errors.Add("No void request is waiting for this payment."); return true; }

            int? requester = p.VoidRequestedById;
            string reason = p.VoidRequestReason ?? "";

            DoVoid(p, reason);   // the reason is the Manager's; the Admin is recorded as the one who voided it
            CloseRequestNotices(paymentId, NotificationStatus.Approved);

            string admin = NameOf(_session.EmployeeId) ?? "The Admin";
            if (requester.HasValue)
                AddNotice(NotificationType.VoidApproved, p, requester,
                          admin + " approved voiding " + Describe(p) + ". Reason: " + Short(reason));
            _repo.Save();
            return true;
        }

        public bool RejectVoid(int paymentId, string? reason, List<string> errors)
        {
            var p = _repo.FindPayment(paymentId);
            if (p == null || !InScope(p.Retainer?.Customer)) return false;

            if (!HasRequest(p)) { errors.Add("No void request is waiting for this payment."); return true; }

            string? clean = CleanReason(reason, errors);
            if (clean == null) return true;

            int? requester = p.VoidRequestedById;
            p.VoidRequestedById = null;
            p.VoidRequestedAt = null;
            p.VoidRequestReason = null;
            Touch(p);
            CloseRequestNotices(paymentId, NotificationStatus.Dismissed);

            string admin = NameOf(_session.EmployeeId) ?? "The Admin";
            if (requester.HasValue)
                AddNotice(NotificationType.VoidRejected, p, requester,
                          admin + " rejected the request to void " + Describe(p) + ". Reason: " + Short(clean));
            _repo.Save();
            return true;
        }

        // A Manager's request that is still waiting
        private static bool HasRequest(Payment p)
        {
            return p.Status == PaymentStatus.Paid && p.VoidRequestedAt != null;
        }

        private void DoVoid(Payment p, string reason)
        {
            p.Status = PaymentStatus.Voided;
            p.VoidReason = reason;
            p.VoidedById = _session.EmployeeId;     // from the token, never from the screen
            p.VoidedAt = DateTime.UtcNow;
            Touch(p);
        }

        private static string? CleanReason(string? reason, List<string> errors)
        {
            string r = (reason ?? "").Trim();
            if (r.Length < 5) { errors.Add("Give a reason of at least 5 characters."); return null; }
            if (r.Length > 300) { errors.Add("The reason can be at most 300 characters."); return null; }
            return r;
        }

        private static string Short(string text)
        {
            return text.Length > 200 ? text.Substring(0, 200) + "..." : text;
        }

        private static string Describe(Payment p)
        {
            return (p.Retainer?.Customer?.Name ?? "a customer") + "'s PHP " + p.Amount.ToString("N2")
                 + " payment for " + p.ForMonth.ToString("MMMM yyyy");
        }

        private string? NameOf(int employeeId)
        {
            return _ctx.Employees.AsNoTracking().Where(e => e.EmployeeId == employeeId).Select(e => e.FullName).FirstOrDefault();
        }

        // recipientId null = the Admin(s)
        private void AddNotice(NotificationType type, Payment p, int? recipientId, string message)
        {
            _ctx.Notifications.Add(new Notification
            {
                Type = type,
                CustomerId = p.Retainer!.CustomerId,
                RetainerId = p.RetainerId,
                ForMonth = p.ForMonth,
                PaymentId = p.PaymentId,
                RecipientId = recipientId,
                Message = message
            });
        }

        private void CloseRequestNotices(int paymentId, NotificationStatus status)
        {
            foreach (var n in _ctx.Notifications
                         .Where(n => n.PaymentId == paymentId && n.Type == NotificationType.VoidRequested && n.Status == NotificationStatus.Open)
                         .ToList())
            {
                n.Status = status;
                n.IsRead = true;
                n.ResolvedAt = DateTime.UtcNow;
                n.ResolvedById = _session.EmployeeId;
                Touch(n);
            }
        }

        private static void Touch(SyncEntity e)
        {
            e.UpdatedAt = DateTime.UtcNow;
            e.IsSynced = false;
        }

        private static PaymentDto ToDto(Payment p)
        {
            return new PaymentDto
            {
                PaymentId = p.PaymentId,
                RetainerId = p.RetainerId,
                CustomerId = p.Retainer?.CustomerId ?? 0,
                CustomerName = p.Retainer?.Customer?.Name ?? "",
                TierName = p.Retainer?.Tier?.Name ?? "",
                ForMonth = p.ForMonth,
                Amount = p.Amount,
                PaidDate = p.PaidDate,
                RecordedByName = p.RecordedBy?.FullName,
                Status = p.Status,
                VoidRequested = HasRequest(p),
                VoidRequestedByName = p.VoidRequestedBy?.FullName,
                VoidRequestedAt = p.VoidRequestedAt,
                VoidRequestReason = p.VoidRequestReason,
                VoidedByName = p.VoidedBy?.FullName,
                VoidedAt = p.VoidedAt,
                VoidReason = p.VoidReason
            };
        }
    }
}