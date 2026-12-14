using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.api.services;
using MomentumCRM.domain.session;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // An agency Admin asks to upgrade, downgrade or cancel. The Super Admin approves or declines.
    // Upgrade: applied when approved. Downgrade and cancellation: they start when the paid period ends (a downgrade is applied when the Super Admin renews).
    [ApiController]
    [Authorize]
    [Route("api/subscription-requests")]
    public class SubscriptionRequestsController : ControllerBase
    {
        private readonly MasterCrmDbContext _master;
        private readonly TenantDbContextFactory _tenants;

        public SubscriptionRequestsController(MasterCrmDbContext master, TenantDbContextFactory tenants)
        {
            _master = master;
            _tenants = tenants;
        }

        // ================= agency Admin =================

        // GET api/subscription-requests/plans   (active plans, so the Admin can compare them)
        [HttpGet("plans")]
        public async Task<ActionResult<List<SubscriptionPlan>>> Plans()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            var plans = await _master.SubscriptionPlans.AsNoTracking()
                .Where(p => p.IsActive && !p.IsArchived).OrderBy(p => p.MonthlyFee).ToListAsync();

            return plans.Select(p => new SubscriptionPlan
            {
                SubscriptionPlanId = p.SubscriptionPlanId,
                Name = p.Name,
                MonthlyFee = p.MonthlyFee,
                MaxUsers = p.MaxUsers,
                MaxBranches = p.MaxBranches,
                HasBusinessIntelligence = p.HasBusinessIntelligence
            }).ToList();
        }

        // GET api/subscription-requests/mine   (this agency's latest requests, newest first)
        [HttpGet("mine")]
        public async Task<ActionResult<List<SubscriptionRequest>>> Mine()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            var rows = await Query().Where(r => r.CompanyId == session.CompanyId)
                .OrderByDescending(r => r.RequestedAt).Take(10).ToListAsync();
            return rows.Select(ForScreen).ToList();
        }

        // POST api/subscription-requests/change   body: { "requestedPlanId": 2, "reason": "..." }
        [HttpPost("change")]
        public async Task<IActionResult> RequestChange(SubscriptionRequest request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            var (sub, problem) = await CurrentActiveAsync(session.CompanyId);
            if (sub == null) return problem!;

            var plan = await _master.SubscriptionPlans.AsNoTracking()
                .FirstOrDefaultAsync(p => p.SubscriptionPlanId == request.RequestedPlanId && p.IsActive && !p.IsArchived);
            if (plan == null) return Problems("Select an active plan.");
            if (plan.SubscriptionPlanId == sub.SubscriptionPlanId) return Problems("That is already your current plan.");

            string reason = Clean(request.Reason);
            if (reason.Length > 500) return Problems("The reason must be 500 characters or less.");

            var pendingProblem = await PendingProblemAsync(session.CompanyId);
            if (pendingProblem != null) return pendingProblem;

            var type = PlanFit.Kind(sub.Plan!, plan);
            if (type == SubscriptionRequestType.Downgrade)
            {
                // refuse early, so the Admin can fix it before asking
                using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
                var errors = PlanFit.Problems(ctx, "Your agency", plan);
                if (errors.Count > 0) return BadRequest(new { Errors = errors });
            }

            _master.SubscriptionRequests.Add(NewRequest(session.CompanyId, sub, type, plan.SubscriptionPlanId, reason));
            await _master.SaveChangesAsync();
            return NoContent();
        }

        // POST api/subscription-requests/cancel   body: { "reason": "..." }
        [HttpPost("cancel")]
        public async Task<IActionResult> RequestCancellation(SubscriptionRequest request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            var (sub, problem) = await CurrentActiveAsync(session.CompanyId);
            if (sub == null) return problem!;

            string reason = Clean(request.Reason);
            if (reason.Length == 0) return Problems("Tell us why you are cancelling.");
            if (reason.Length > 500) return Problems("The reason must be 500 characters or less.");

            bool alreadyCancelling = await _master.SubscriptionRequests.AnyAsync(r => r.CompanyId == session.CompanyId
                && r.Type == SubscriptionRequestType.Cancellation && r.Status == SubscriptionRequestStatus.Approved && r.AppliedAt == null);
            if (alreadyCancelling) return Problems("Your cancellation is already approved. Your access ends on " + sub.EndDate.ToString("MMM d, yyyy") + ".");

            var pendingProblem = await PendingProblemAsync(session.CompanyId);
            if (pendingProblem != null) return pendingProblem;

            _master.SubscriptionRequests.Add(NewRequest(session.CompanyId, sub, SubscriptionRequestType.Cancellation, null, reason));
            await _master.SaveChangesAsync();
            return NoContent();
        }

        // PUT api/subscription-requests/5/withdraw   (only while it is still pending)
        [HttpPut("{id}/withdraw")]
        public async Task<IActionResult> Withdraw(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            var r = await _master.SubscriptionRequests
                .FirstOrDefaultAsync(x => x.SubscriptionRequestId == id && x.CompanyId == session.CompanyId);
            if (r == null) return NotFound();
            if (r.Status != SubscriptionRequestStatus.Pending) return Problems("Only a pending request can be withdrawn.");

            r.Status = SubscriptionRequestStatus.Withdrawn;
            r.DecidedAt = DateTime.UtcNow;
            await _master.SaveChangesAsync();
            return NoContent();
        }

        // ================= Super Admin =================

        // GET api/subscription-requests?pendingOnly=true
        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<List<SubscriptionRequest>>> List(bool pendingOnly = false)
        {
            var query = Query();
            if (pendingOnly) query = query.Where(r => r.Status == SubscriptionRequestStatus.Pending);

            var rows = await query.OrderBy(r => r.Status).ThenByDescending(r => r.RequestedAt).Take(200).ToListAsync();
            return rows.Select(ForScreen).ToList();
        }

        // PUT api/subscription-requests/5/approve   body: { "decisionNote": "..." }
        [HttpPut("{id}/approve")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Approve(int id, SubscriptionRequest decision)
        {
            var r = await _master.SubscriptionRequests.Include(x => x.Company).Include(x => x.RequestedPlan)
                .FirstOrDefaultAsync(x => x.SubscriptionRequestId == id);
            if (r == null) return NotFound();
            if (r.Status != SubscriptionRequestStatus.Pending) return Problems("This request is already " + r.Status.ToString().ToLower() + ".");

            string note = Clean(decision.DecisionNote);
            if (note.Length > 500) return Problems("The note must be 500 characters or less.");

            var sub = await _master.CompanySubscriptions.FirstOrDefaultAsync(s => s.CompanySubscriptionId == r.CompanySubscriptionId);
            var latest = await _master.CompanySubscriptions.Where(s => s.CompanyId == r.CompanyId)
                .OrderByDescending(s => s.StartDate).ThenByDescending(s => s.CompanySubscriptionId).FirstOrDefaultAsync();
            if (sub == null || latest == null || latest.CompanySubscriptionId != sub.CompanySubscriptionId)
                return Problems("The agency's subscription has changed since this request was sent. Decline it and ask them to send a new one.");

            if (r.Type != SubscriptionRequestType.Cancellation)
            {
                var plan = r.RequestedPlan;
                if (plan == null || !plan.IsActive || plan.IsArchived) return Problems("The requested plan is no longer available. Decline this request.");

                if (r.Type == SubscriptionRequestType.Downgrade)
                {
                    var errors = await PlanFit.ProblemsAsync(_master, _tenants, r.Company!, plan);
                    if (errors.Count > 0) return BadRequest(new { Errors = errors });
                }
                else
                {
                    sub.SubscriptionPlanId = plan.SubscriptionPlanId;    // an upgrade starts now, the end date stays
                    r.AppliedAt = DateTime.UtcNow;
                }
            }

            await CloseOpenAsync(r.CompanyId, r.SubscriptionRequestId);
            r.Status = SubscriptionRequestStatus.Approved;
            r.DecidedAt = DateTime.UtcNow;
            r.DecidedBy = Short(UserName());
            r.DecisionNote = note.Length == 0 ? null : note;
            await _master.SaveChangesAsync();
            return NoContent();
        }

        // PUT api/subscription-requests/5/decline   body: { "decisionNote": "..." }  (a reason is required)
        [HttpPut("{id}/decline")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Decline(int id, SubscriptionRequest decision)
        {
            var r = await _master.SubscriptionRequests.FirstOrDefaultAsync(x => x.SubscriptionRequestId == id);
            if (r == null) return NotFound();
            if (r.Status != SubscriptionRequestStatus.Pending) return Problems("This request is already " + r.Status.ToString().ToLower() + ".");

            string note = Clean(decision.DecisionNote);
            if (note.Length == 0) return Problems("Write a short reason, so the agency knows why.");
            if (note.Length > 500) return Problems("The reason must be 500 characters or less.");

            r.Status = SubscriptionRequestStatus.Declined;
            r.DecidedAt = DateTime.UtcNow;
            r.DecidedBy = Short(UserName());
            r.DecisionNote = note;
            await _master.SaveChangesAsync();
            return NoContent();
        }

        // ================= helpers =================

        private IQueryable<SubscriptionRequest> Query()
        {
            return _master.SubscriptionRequests.AsNoTracking()
                .Include(r => r.Company).Include(r => r.CurrentPlan).Include(r => r.RequestedPlan).Include(r => r.Subscription);
        }

        // A fresh copy with the names filled in and the navigation properties left out
        private static SubscriptionRequest ForScreen(SubscriptionRequest r)
        {
            return new SubscriptionRequest
            {
                SubscriptionRequestId = r.SubscriptionRequestId,
                CompanyId = r.CompanyId,
                CompanySubscriptionId = r.CompanySubscriptionId,
                CurrentPlanId = r.CurrentPlanId,
                RequestedPlanId = r.RequestedPlanId,
                Type = r.Type,
                Status = r.Status,
                Reason = r.Reason,
                RequestedBy = r.RequestedBy,
                RequestedAt = r.RequestedAt,
                DecidedBy = r.DecidedBy,
                DecidedAt = r.DecidedAt,
                DecisionNote = r.DecisionNote,
                AppliedAt = r.AppliedAt,
                AgencyName = r.Company?.CompanyName ?? "",
                AgencyCode = r.Company?.CompanyCode ?? "",
                CurrentPlanName = r.CurrentPlan?.Name ?? "",
                RequestedPlanName = r.RequestedPlan?.Name,
                PeriodEnd = r.Subscription?.EndDate
            };
        }

        private SubscriptionRequest NewRequest(int companyId, CompanySubscription sub, SubscriptionRequestType type, int? planId, string reason)
        {
            return new SubscriptionRequest
            {
                CompanyId = companyId,
                CompanySubscriptionId = sub.CompanySubscriptionId,
                CurrentPlanId = sub.SubscriptionPlanId,
                RequestedPlanId = planId,
                Type = type,
                Status = SubscriptionRequestStatus.Pending,
                Reason = reason.Length == 0 ? null : reason,
                RequestedBy = Short(UserName()),
                RequestedAt = DateTime.UtcNow
            };
        }

        // The agency's current period, if it is really in force
        private async Task<(CompanySubscription? Sub, IActionResult? Problem)> CurrentActiveAsync(int companyId)
        {
            var sub = await _master.CompanySubscriptions.Include(s => s.Plan)
                .Where(s => s.CompanyId == companyId)
                .OrderByDescending(s => s.StartDate).ThenByDescending(s => s.CompanySubscriptionId)
                .FirstOrDefaultAsync();

            if (sub == null || sub.Plan == null || sub.Status != SubscriptionStatus.Active || sub.EndDate.Date < DateTime.Today)
                return (null, Problems("Your subscription is not active, so it can't be changed here. Contact the system administrator."));
            return (sub, null);
        }

        private async Task<IActionResult?> PendingProblemAsync(int companyId)
        {
            bool pending = await _master.SubscriptionRequests.AnyAsync(r => r.CompanyId == companyId && r.Status == SubscriptionRequestStatus.Pending);
            return pending ? Problems("You already have a request waiting for the system administrator. Withdraw it first to send another.") : null;
        }

        // A newly approved request replaces older approved ones that haven't started yet
        private async Task CloseOpenAsync(int companyId, int exceptId)
        {
            var open = await _master.SubscriptionRequests
                .Where(x => x.CompanyId == companyId && x.SubscriptionRequestId != exceptId
                         && x.Status == SubscriptionRequestStatus.Approved && x.AppliedAt == null)
                .ToListAsync();
            foreach (var x in open)
            {
                x.Status = SubscriptionRequestStatus.Withdrawn;
                x.DecisionNote = "Replaced by a newer approved request.";
            }
        }

        private static string Clean(string? text)
        {
            return (text ?? "").Trim();
        }

        // The login name from the token. Used for who asked and who decided (the Super Admin has no employee record, so the session isn't read here).
        private string? UserName()
        {
            return User.FindFirst("username")?.Value ?? User.Identity?.Name;
        }

        private static string Short(string? text)
        {
            string t = (text ?? "").Trim();
            return t.Length > 100 ? t.Substring(0, 100) : t;
        }

        private IActionResult Problems(string message)
        {
            return BadRequest(new { Errors = new List<string> { message } });
        }
    }
}