using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Open Retention (Admin and Manager, Business Intelligence plans): offer a promotion to a customer the Dashboard shows is at risk.
    // An Admin can act on any customer (optionally one branch); a Manager only on the customers they handle.
    // The basis for the offer (the BI data) is saved on the retainer with the promotion.
    [ApiController]
    [Authorize]
    [Route("api/retention")]
    public class RetentionController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;
        private readonly MasterCrmDbContext _master;
        private readonly BrevoEmailSender _email;

        public RetentionController(TenantDbContextFactory tenants, MasterCrmDbContext master, IConfiguration config)
        {
            _tenants = tenants;
            _master = master;
            _email = new BrevoEmailSender(config);
        }

        // GET api/retention/retainers?branchId=2   (Active retainers; the screen keeps the ones whose customer is at risk)
        [HttpGet("retainers")]
        public ActionResult<List<Retainer>> Retainers(int? branchId = null)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin && session.Role != Role.Manager) return Forbid();
            if (!PlanFeatures.For(_master, session.CompanyId).BusinessIntelligence)
                return StatusCode(403, new ErrorResponse { Errors = new List<string> { "Business Intelligence isn't included in your plan." } });

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var query = ctx.Retainers.AsNoTracking()
                .Include(r => r.Customer)
                .Include(r => r.Tier)
                .Include(r => r.Promotion)
                .Where(r => r.Status == RetainerStatus.Active && !r.IsArchived);
            if (session.Role == Role.Manager)
                query = query.Where(r => r.Customer != null && r.Customer.ManagerId == session.EmployeeId);
            else if (branchId != null)
                query = query.Where(r => r.Customer != null && r.Customer.BranchId == branchId);

            var list = query.OrderBy(r => r.Customer!.Name).ToList();
            foreach (var r in list)
            {
                r.CustomerName = r.Customer?.Name;
                r.TierName = r.Tier?.Name;
                r.MonthlyFee = r.Tier?.MonthlyFee ?? 0;
                r.PromotionName = r.Promotion?.Name;
                r.PercentOff = r.Promotion?.PercentOff ?? 0;
                r.Customer = null;
                r.Tier = null;
                r.Promotion = null;
            }
            return list;
        }

        // PUT api/retention/offer   body: RetainerId, PromotionId, PromotionReason
        [HttpPut("offer")]
        public IActionResult Offer(Retainer x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin && session.Role != Role.Manager) return Forbid();
            if (!PlanFeatures.For(_master, session.CompanyId).BusinessIntelligence)
                return StatusCode(403, new ErrorResponse { Errors = new List<string> { "Business Intelligence isn't included in your plan." } });

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);

            var retainer = ctx.Retainers.FirstOrDefault(r => r.RetainerId == x.RetainerId);
            if (retainer == null) return NotFound();

            // A Manager can only act on the customers they handle
            if (session.Role == Role.Manager)
            {
                int? handledBy = ctx.Customers.Where(c => c.CustomerId == retainer.CustomerId).Select(c => c.ManagerId).FirstOrDefault();
                if (handledBy != session.EmployeeId) return Forbid();
            }

            var errors = new List<string>();
            if (retainer.Status != RetainerStatus.Active || retainer.IsArchived) errors.Add("Only an Active retainer can be offered a promotion.");

            var promotion = x.PromotionId == null ? null : ctx.Promotions.FirstOrDefault(p => p.PromotionId == x.PromotionId);
            DateTime today = DateTime.Today;
            if (promotion == null) errors.Add("Choose a promotion.");
            else
            {
                if (!promotion.IsActive || promotion.IsArchived) errors.Add("This promotion is not available.");
                if (today < promotion.StartDate.Date || today > promotion.EndDate.Date) errors.Add("This promotion is outside its start and end dates.");
                if (promotion.RetainerTierId != null && promotion.RetainerTierId != retainer.RetainerTierId) errors.Add("This promotion is for a different tier.");
                if (retainer.PromotionId == promotion.PromotionId) errors.Add("The customer already has this promotion.");
            }

            string reason = (x.PromotionReason ?? "").Trim();
            if (reason.Length == 0) errors.Add("An offer needs its basis: the Business Intelligence data behind it.");
            if (reason.Length > 300) reason = reason.Substring(0, 300);

            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            retainer.PromotionId = promotion!.PromotionId;
            retainer.PromotionReason = reason;

            // The history row is saved in the same step as the change, so one can't exist without the other
            ctx.RetentionActions.Add(new RetentionAction
            {
                CustomerId = retainer.CustomerId,
                RetainerId = retainer.RetainerId,
                PromotionId = promotion.PromotionId,
                ActionType = RetentionActionType.Offered,
                PromotionName = promotion.Name,
                PercentOff = promotion.PercentOff,
                Reason = reason,
                PerformedById = Convert.ToInt32(session.EmployeeId),
                PerformedAt = DateTime.UtcNow
            });
            ctx.SaveChanges();
            return NoContent();
        }

        // GET api/retention/history?branchId=2   (the customer actions history, newest first, last 500)
        // Admin sees every customer (or one branch); a Manager sees only the customers they handle.
        [HttpGet("history")]
        public ActionResult<List<RetentionAction>> History(int? branchId = null)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin && session.Role != Role.Manager) return Forbid();
            if (!PlanFeatures.For(_master, session.CompanyId).BusinessIntelligence)
                return StatusCode(403, new ErrorResponse { Errors = new List<string> { "Business Intelligence isn't included in your plan." } });

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var query = ctx.RetentionActions.AsNoTracking().Include(a => a.Customer).Include(a => a.PerformedBy).AsQueryable();
            if (session.Role == Role.Manager)
                query = query.Where(a => a.Customer != null && a.Customer.ManagerId == session.EmployeeId);
            else if (branchId != null)
                query = query.Where(a => a.Customer != null && a.Customer.BranchId == branchId);

            var list = query.OrderByDescending(a => a.PerformedAt).Take(500).ToList();
            foreach (var a in list)
            {
                a.CustomerName = a.Customer?.Name;
                a.PerformedByName = a.PerformedBy?.FullName;
                a.Customer = null;
                a.PerformedBy = null;
            }
            return list;
        }

        // PUT api/retention/remove/12   body: Reason (why it is taken back; required and saved in the history)
        // (takes back a promotion that Open Retention offered; the retainer returns to the full fee)
        // Only offers made here can be removed here. Any other promotion is changed on the Retainers screen.
        [HttpPut("remove/{retainerId}")]
        public IActionResult Remove(int retainerId, RetentionAction x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin && session.Role != Role.Manager) return Forbid();
            if (!PlanFeatures.For(_master, session.CompanyId).BusinessIntelligence)
                return StatusCode(403, new ErrorResponse { Errors = new List<string> { "Business Intelligence isn't included in your plan." } });

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);

            var retainer = ctx.Retainers.FirstOrDefault(r => r.RetainerId == retainerId);
            if (retainer == null) return NotFound();

            if (session.Role == Role.Manager)
            {
                int? handledBy = ctx.Customers.Where(c => c.CustomerId == retainer.CustomerId).Select(c => c.ManagerId).FirstOrDefault();
                if (handledBy != session.EmployeeId) return Forbid();
            }

            if (retainer.PromotionId == null || string.IsNullOrEmpty(retainer.PromotionReason))
                return BadRequest(new ErrorResponse { Errors = new List<string> { "This promotion was not offered through Open Retention. Change it on the Retainers screen." } });

            string why = (x?.Reason ?? "").Trim();
            if (why.Length == 0)
                return BadRequest(new ErrorResponse { Errors = new List<string> { "Say why the promotion is being removed." } });
            if (why.Length > 300) why = why.Substring(0, 300);

            var promotion = ctx.Promotions.FirstOrDefault(p => p.PromotionId == retainer.PromotionId);
            ctx.RetentionActions.Add(new RetentionAction
            {
                CustomerId = retainer.CustomerId,
                RetainerId = retainer.RetainerId,
                PromotionId = retainer.PromotionId,
                ActionType = RetentionActionType.Removed,
                PromotionName = promotion?.Name ?? "",
                PercentOff = promotion?.PercentOff ?? 0,
                Reason = why,
                PerformedById = Convert.ToInt32(session.EmployeeId),
                PerformedAt = DateTime.UtcNow
            });

            retainer.PromotionId = null;
            retainer.PromotionReason = null;
            ctx.SaveChanges();
            return NoContent();
        }

        // PUT api/retention/email/12   (tells the customer about the promotion their retainer now has, through Brevo)
        // Separate from the offer so a failed email never undoes it; the screen shows the result.
        [HttpPut("email/{retainerId}")]
        public async Task<IActionResult> Email(int retainerId)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin && session.Role != Role.Manager) return Forbid();
            if (!PlanFeatures.For(_master, session.CompanyId).BusinessIntelligence)
                return StatusCode(403, new ErrorResponse { Errors = new List<string> { "Business Intelligence isn't included in your plan." } });

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);

            var retainer = ctx.Retainers.AsNoTracking()
                .Include(r => r.Customer).Include(r => r.Tier).Include(r => r.Promotion)
                .FirstOrDefault(r => r.RetainerId == retainerId);
            if (retainer == null || retainer.Customer == null) return NotFound();

            // A Manager can only write to the customers they handle
            if (session.Role == Role.Manager && retainer.Customer.ManagerId != session.EmployeeId) return Forbid();

            if (retainer.Promotion == null || retainer.Tier == null)
                return BadRequest(new ErrorResponse { Errors = new List<string> { "No promotion has been offered on this retainer." } });

            string to = (retainer.Customer.Email ?? "").Trim();
            if (!to.Contains('@'))
            {
                string noAddress = retainer.Customer.Name + " has no email address on record.";
                LogEmail(ctx, retainer, session, RetentionActionType.EmailFailed, noAddress);
                return BadRequest(new ErrorResponse { Errors = new List<string> { noAddress } });
            }

            var promo = retainer.Promotion;
            decimal fee = Math.Round(retainer.Tier.MonthlyFee * (1 - promo.PercentOff / 100m), 2);
            string customer = WebUtility.HtmlEncode(retainer.Customer.Name);
            string agency = WebUtility.HtmlEncode(session.CompanyName);

            string html =
                "<p>Hi " + customer + ",</p>" +
                "<p>Thank you for being a client of " + agency + ". As a thank-you, we'd like to offer you <b>" + WebUtility.HtmlEncode(promo.Name) + "</b>: " +
                promo.PercentOff.ToString("0.##") + "% off your " + WebUtility.HtmlEncode(retainer.Tier.Name) + " retainer.</p>" +
                "<p>Your monthly fee comes to <b>PHP " + fee.ToString("N2") + "</b>, available until " + promo.EndDate.ToString("MMMM d, yyyy") + ".</p>" +
                "<p>If you have any questions, just reply to your account manager.</p>" +
                "<p>" + agency + "</p>";

            string? error = await _email.SendAsync(to, retainer.Customer.Name, "A special offer from " + session.CompanyName, html);
            // 400, not 502, so the screen shows the reason (it only reads the message on 400/409)
            if (error != null)
            {
                LogEmail(ctx, retainer, session, RetentionActionType.EmailFailed, error);
                return BadRequest(new ErrorResponse { Errors = new List<string> { error } });
            }

            LogEmail(ctx, retainer, session, RetentionActionType.Emailed, "Offer emailed to " + to + ".");
            return NoContent();
        }

        // Every email attempt goes in the customer actions history, sent or not
        private static void LogEmail(TenantCrmDbContext ctx, Retainer retainer, UserSession session, RetentionActionType type, string reason)
        {
            if (reason.Length > 300) reason = reason.Substring(0, 300);
            ctx.RetentionActions.Add(new RetentionAction
            {
                CustomerId = retainer.CustomerId,
                RetainerId = retainer.RetainerId,
                PromotionId = retainer.PromotionId,
                ActionType = type,
                PromotionName = retainer.Promotion?.Name ?? "",
                PercentOff = retainer.Promotion?.PercentOff ?? 0,
                Reason = reason,
                PerformedById = Convert.ToInt32(session.EmployeeId),
                PerformedAt = DateTime.UtcNow
            });
            ctx.SaveChanges();
        }
    }
}