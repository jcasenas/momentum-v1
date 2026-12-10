using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager can see and record payments. The logic lives here, over the repository.
    // Voiding: an Admin voids at once (with a reason). A Manager can only ask, and the Admin approves or rejects.
    // The reason travels in Payment.VoidReason for all four void actions.
    [ApiController]
    [Authorize]
    [Route("api/payments")]
    public class PaymentsController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public PaymentsController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // Admin sees every branch; Managers only their own branch
        private static int? EffectiveBranch(UserSession session, int? requestedBranchId)
        {
            return session.Role == Role.Admin ? requestedBranchId : session.BranchId;
        }

        private static bool InScope(UserSession session, Customer? c)
        {
            return c != null && (session.Role == Role.Admin || c.BranchId == session.BranchId);
        }

        // GET api/payments?branchId=2   (saved payments plus Pending rows for retainers not paid this month)
        [HttpGet]
        public ActionResult<List<Payment>> Ledger(int? branchId)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PaymentRepository(ctx);

            int? branch = EffectiveBranch(session, branchId);
            DateTime today = DateTime.Today;
            var thisMonth = new DateTime(today.Year, today.Month, 1);

            var saved = repo.GetPayments(branch);

            // Pending: Active retainers that have no payment recorded for this month yet
            var paidIds = saved
                .Where(p => p.ForMonth == thisMonth && p.Status == PaymentStatus.Paid)
                .Select(p => p.RetainerId)
                .ToHashSet();

            var pending = repo.GetActiveRetainers(branch)
                .Where(r => r.StartDate.Date < thisMonth.AddMonths(1) && !paidIds.Contains(r.RetainerId))
                .Select(r => new Payment
                {
                    PaymentId = 0,
                    RetainerId = r.RetainerId,
                    CustomerId = r.CustomerId,
                    CustomerName = r.Customer?.Name ?? "",
                    TierName = r.Tier?.Name ?? "",
                    ForMonth = thisMonth,
                    Amount = LapseService.Expected(r),
                    Status = PaymentStatus.Pending
                })
                .ToList();

            var rows = saved.Select(ForScreen).ToList();
            rows.AddRange(pending);

            // newest month first, and within a month Pending first, then the latest paid
            return rows
                .OrderByDescending(p => p.ForMonth)
                .ThenBy(p => p.Status == PaymentStatus.Pending ? 0 : 1)
                .ThenByDescending(p => p.PaidDate)
                .ToList();
        }

        // GET api/payments/retainers   (one row per retainer with what it should pay: RetainerId, CustomerName, TierName, Amount. Active retainers, plus the ones paused for an overdue payment: paying is how they resume)
        [HttpGet("retainers")]
        public ActionResult<List<Payment>> Retainers()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PaymentRepository(ctx);
            int? branch = EffectiveBranch(session, null);

            return repo.GetActiveRetainers(branch)
                .Concat(new LapseService(ctx, session).LapsePausedRetainers(branch))
                .Select(r => new Payment
                {
                    RetainerId = r.RetainerId,
                    CustomerId = r.CustomerId,
                    CustomerName = r.Customer?.Name ?? "",
                    TierName = r.Tier?.Name ?? "",
                    Amount = LapseService.Expected(r),
                    Status = PaymentStatus.Pending
                })
                .ToList();
        }

        // POST api/payments   (the body is a Payment with RetainerId, ForMonth, Amount and PaidDate; returns the new id)
        [HttpPost]
        public ActionResult<int> Record(Payment request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            var errors = PaymentRules.Validate(request, DateTime.Today);
            if (errors.Count > 0) return Problems(errors);

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PaymentRepository(ctx);
            var lapse = new LapseService(ctx, session);

            var forMonth = new DateTime(request.ForMonth.Year, request.ForMonth.Month, 1);

            var retainer = repo.FindRetainer(request.RetainerId);
            if (retainer == null || !InScope(session, retainer.Customer))
                errors.Add("Select a valid retainer.");
            else if (retainer.IsArchived || (retainer.Status != RetainerStatus.Active && !lapse.IsLapsePaused(retainer.RetainerId)))
                errors.Add("Only an Active retainer, or one paused for an overdue payment, can receive payments.");
            else if (forMonth < new DateTime(retainer.StartDate.Year, retainer.StartDate.Month, 1))
                errors.Add("That month is before the retainer started.");
            else if (repo.PaymentExists(request.RetainerId, forMonth))
                errors.Add("A payment for this retainer and month is already recorded. Void it first to record it again.");
            else if (repo.CustomerPaymentExists(retainer.CustomerId, forMonth))
                errors.Add("This customer already has a payment recorded for that month on another retainer. Void it first to record it again.");

            if (errors.Count > 0) return Problems(errors);

            try
            {
                int newId = repo.Add(new Payment
                {
                    RetainerId = request.RetainerId,
                    ForMonth = forMonth,
                    Amount = request.Amount,
                    PaidDate = request.PaidDate.Date,
                    RecordedById = session.EmployeeId,      // from the token, never from the screen
                    Status = PaymentStatus.Paid
                });

                // May resume a retainer that was paused for lateness, and closes the notices this payment settles
                lapse.AfterPayment(request.RetainerId);
                return newId;
            }
            catch (DbUpdateException)
            {
                // Two requests at once: the unique index (one payment per retainer per month) stopped the second one
                if (repo.PaymentExists(request.RetainerId, forMonth))
                    return Problems("A payment for this retainer and month is already recorded. Void it first to record it again.");
                throw;
            }
        }

        // PUT api/payments/12/void   { "voidReason": "..." }   (Admin: voids it now)
        [HttpPut("{id}/void")]
        public IActionResult Void(int id, Payment request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PaymentRepository(ctx);
            var p = repo.FindPayment(id);
            if (p == null || !InScope(session, p.Retainer?.Customer)) return NotFound();

            if (p.Status != PaymentStatus.Paid) return Problems("Only a paid payment can be voided.");
            if (HasRequest(p)) return Problems("A Manager has asked to void this payment. Approve or reject that request instead.");

            var errors = new List<string>();
            string? reason = CleanReason(request.VoidReason, errors);
            if (reason == null) return Problems(errors);

            DoVoid(session, p, reason);
            repo.Save();
            return NoContent();
        }

        // PUT api/payments/12/void-request   { "voidReason": "..." }   (Manager: asks the Admin)
        [HttpPut("{id}/void-request")]
        public IActionResult RequestVoid(int id, Payment request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Manager) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PaymentRepository(ctx);
            var p = repo.FindPayment(id);
            if (p == null || !InScope(session, p.Retainer?.Customer)) return NotFound();

            if (p.Status != PaymentStatus.Paid) return Problems("Only a paid payment can be voided.");
            if (HasRequest(p)) return Problems("A void request for this payment is already waiting for the Admin.");

            var errors = new List<string>();
            string? reason = CleanReason(request.VoidReason, errors);
            if (reason == null) return Problems(errors);

            p.VoidRequestedById = session.EmployeeId;
            p.VoidRequestedAt = DateTime.UtcNow;
            p.VoidRequestReason = reason;
            LapseService.Touch(p);

            string who = NameOf(ctx, session.EmployeeId) ?? "A Manager";
            AddNotice(ctx, NotificationType.VoidRequested, p, null,
                      who + " asked to void " + Describe(p) + ". Reason: " + Short(reason));
            repo.Save();
            return NoContent();
        }

        // PUT api/payments/12/void-request/approve   (Admin)
        [HttpPut("{id}/void-request/approve")]
        public IActionResult ApproveVoid(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PaymentRepository(ctx);
            var p = repo.FindPayment(id);
            if (p == null || !InScope(session, p.Retainer?.Customer)) return NotFound();

            if (!HasRequest(p)) return Problems("No void request is waiting for this payment.");

            int? requester = p.VoidRequestedById;
            string reason = p.VoidRequestReason ?? "";

            DoVoid(session, p, reason);   // the reason is the Manager's; the Admin is recorded as the one who voided it
            CloseRequestNotices(ctx, session, id, NotificationStatus.Approved);

            string admin = NameOf(ctx, session.EmployeeId) ?? "The Admin";
            if (requester.HasValue)
                AddNotice(ctx, NotificationType.VoidApproved, p, requester,
                          admin + " approved voiding " + Describe(p) + ". Reason: " + Short(reason));
            repo.Save();
            return NoContent();
        }

        // PUT api/payments/12/void-request/reject   { "voidReason": "..." }   (Admin)
        [HttpPut("{id}/void-request/reject")]
        public IActionResult RejectVoid(int id, Payment request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PaymentRepository(ctx);
            var p = repo.FindPayment(id);
            if (p == null || !InScope(session, p.Retainer?.Customer)) return NotFound();

            if (!HasRequest(p)) return Problems("No void request is waiting for this payment.");

            var errors = new List<string>();
            string? reason = CleanReason(request.VoidReason, errors);
            if (reason == null) return Problems(errors);

            int? requester = p.VoidRequestedById;
            p.VoidRequestedById = null;
            p.VoidRequestedAt = null;
            p.VoidRequestReason = null;
            LapseService.Touch(p);
            CloseRequestNotices(ctx, session, id, NotificationStatus.Dismissed);

            string admin = NameOf(ctx, session.EmployeeId) ?? "The Admin";
            if (requester.HasValue)
                AddNotice(ctx, NotificationType.VoidRejected, p, requester,
                          admin + " rejected the request to void " + Describe(p) + ". Reason: " + Short(reason));
            repo.Save();
            return NoContent();
        }

        // =============== helpers ===============
        private BadRequestObjectResult Problems(string message)
        {
            return Problems(new List<string> { message });
        }

        private BadRequestObjectResult Problems(List<string> errors)
        {
            return BadRequest(new ErrorResponse { Errors = errors });
        }

        // A Manager's request that is still waiting
        private static bool HasRequest(Payment p)
        {
            return p.Status == PaymentStatus.Paid && p.VoidRequestedAt != null;
        }

        private static void DoVoid(UserSession session, Payment p, string reason)
        {
            p.Status = PaymentStatus.Voided;
            p.VoidReason = reason;
            p.VoidedById = session.EmployeeId;     // from the token, never from the screen
            p.VoidedAt = DateTime.UtcNow;
            LapseService.Touch(p);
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

        private static string? NameOf(TenantCrmDbContext ctx, int employeeId)
        {
            return ctx.Employees.AsNoTracking().Where(e => e.EmployeeId == employeeId).Select(e => e.FullName).FirstOrDefault();
        }

        // recipientId null = the Admin(s)
        private static void AddNotice(TenantCrmDbContext ctx, NotificationType type, Payment p, int? recipientId, string message)
        {
            ctx.Notifications.Add(new Notification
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

        private static void CloseRequestNotices(TenantCrmDbContext ctx, UserSession session, int paymentId, NotificationStatus status)
        {
            foreach (var n in ctx.Notifications
                         .Where(n => n.PaymentId == paymentId && n.Type == NotificationType.VoidRequested && n.Status == NotificationStatus.Open)
                         .ToList())
            {
                n.Status = status;
                n.IsRead = true;
                n.ResolvedAt = DateTime.UtcNow;
                n.ResolvedById = session.EmployeeId;
                LapseService.Touch(n);
            }
        }

        // Fills in the names for the screen and removes the navigation properties, so nothing private leaves the server
        private static Payment ForScreen(Payment p)
        {
            p.CustomerId = p.Retainer?.CustomerId ?? 0;
            p.CustomerName = p.Retainer?.Customer?.Name ?? "";
            p.TierName = p.Retainer?.Tier?.Name ?? "";
            p.RecordedByName = p.RecordedBy?.FullName;
            p.VoidRequested = HasRequest(p);
            p.VoidRequestedByName = p.VoidRequestedBy?.FullName;
            p.VoidedByName = p.VoidedBy?.FullName;

            p.Retainer = null;
            p.RecordedBy = null;
            p.VoidRequestedBy = null;
            p.VoidedBy = null;
            return p;
        }
    }
}