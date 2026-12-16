using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.api.services;
using MomentumCRM.domain.session;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.Controllers
{
    // Notices about overdue payments and payment void requests. The Admin sees theirs and decides on them.
    // A Manager sees only the answers to their own void requests, and can mark them as noted.
    [ApiController]
    [Authorize]
    [Route("api/notifications")]
    public class NotificationsController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;
        private readonly BrevoEmailSender _email;

        public NotificationsController(TenantDbContextFactory tenants, IConfiguration config)
        {
            _tenants = tenants;
            _email = new BrevoEmailSender(config);
        }

        // The notices meant for the person asking: a Manager sees the ones addressed to them, the Admin the rest
        private static IQueryable<Notification> Mine(UserSession session, IQueryable<Notification> q)
        {
            if (session.Role == Role.Manager)
            {
                int me = session.EmployeeId;
                return q.Where(n => n.RecipientId == me);
            }
            return q.Where(n => n.RecipientId == null);
        }

        // GET api/notifications?openOnly=true&branchId=2
        [HttpGet]
        public ActionResult<List<Notification>> List(bool openOnly = true, int? branchId = null)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            IQueryable<Notification> q = Mine(session, ctx.Notifications.AsNoTracking().Include(n => n.Customer).Include(n => n.ResolvedBy));
            if (openOnly) q = q.Where(n => n.Status == NotificationStatus.Open);
            if (branchId != null && session.Role != Role.Manager)
                q = q.Where(n => n.Customer != null && n.Customer.BranchId == branchId);

            return q.OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.NotificationId).Take(300).ToList()
                .Select(ForScreen)
                .ToList();
        }

        // GET api/notifications/unread-count
        [HttpGet("unread-count")]
        public ActionResult<int> UnreadCount()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return Mine(session, ctx.Notifications).Count(n => n.Status == NotificationStatus.Open && !n.IsRead);
        }

        // PUT api/notifications/read-all
        [HttpPut("read-all")]
        public IActionResult ReadAll()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            foreach (var n in Mine(session, ctx.Notifications).Where(n => !n.IsRead).ToList())
            {
                n.IsRead = true;
                LapseService.Touch(n);
            }
            ctx.SaveChanges();
            return NoContent();
        }

        // PUT api/notifications/5/approve   (pause the work, or end the contract; the customer is then emailed what happened)
        [HttpPut("{id}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var lapse = new LapseService(ctx, session);

            var n = Mine(session, ctx.Notifications).FirstOrDefault(x => x.NotificationId == id);
            if (n == null) return NotFound();

            if (n.Status != NotificationStatus.Open) return Problems("This notice was already handled.");
            if (!LapseService.LapseTypes.Contains(n.Type) || n.Type == NotificationType.PaymentReminder) return Problems("This notice can only be dismissed.");

            // The payment may have come in since the notice was raised
            var item = lapse.FindOverdue(null, n.RetainerId).FirstOrDefault();
            if (item == null || item.ForMonth != n.ForMonth)
            {
                lapse.Close(n, NotificationStatus.Resolved);
                ctx.SaveChanges();
                return Problems("That payment has been received since this notice was raised. Nothing was changed.");
            }

            var retainer = ctx.Retainers.First(r => r.RetainerId == n.RetainerId);
            var customer = ctx.Customers.First(c => c.CustomerId == n.CustomerId);

            if (n.Type == NotificationType.PausePending)
            {
                if (retainer.Status != RetainerStatus.Active) return Problems("The retainer is not Active.");

                retainer.Status = RetainerStatus.Paused;
                LapseService.Touch(retainer);
                if (customer.Status == CustomerStatus.Active)
                {
                    customer.Status = CustomerStatus.Paused;
                    LapseService.Touch(customer);
                }
            }
            else
            {
                // End the agreement: contract Terminated, retainers Cancelled, customer Churned. Payments owed stay on record.
                foreach (var c in ctx.Contracts.Where(c => c.CustomerId == customer.CustomerId && c.Status == ContractStatus.Active).ToList())
                {
                    c.Status = ContractStatus.Terminated;
                    LapseService.Touch(c);
                }
                foreach (var r in ctx.Retainers.Where(r => r.CustomerId == customer.CustomerId && r.Status != RetainerStatus.Cancelled).ToList())
                {
                    r.Status = RetainerStatus.Cancelled;
                    LapseService.Touch(r);
                }
                customer.Status = CustomerStatus.Churned;
                LapseService.Touch(customer);

                // pause notices for the same customer have nothing left to decide
                foreach (var other in ctx.Notifications.Where(x => x.CustomerId == customer.CustomerId && x.Status == NotificationStatus.Open
                                                                && x.NotificationId != n.NotificationId && LapseService.LapseTypes.Contains(x.Type)).ToList())
                    lapse.Close(other, NotificationStatus.Resolved);
            }

            lapse.Close(n, NotificationStatus.Approved);
            ctx.SaveChanges();

            // Now that it is true, tell the customer. A failed email never undoes the decision: it is logged, and Remind on the Payments screen can send it again.
            ReminderStage told = n.Type == NotificationType.PausePending ? ReminderStage.Paused : ReminderStage.Terminated;
            await new PaymentReminderService(ctx, _email).SendAsync(n.RetainerId, n.ForMonth, told, session.EmployeeId, session.CompanyName);
            return NoContent();
        }

        // PUT api/notifications/5/dismiss
        [HttpPut("{id}/dismiss")]
        public IActionResult Dismiss(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var n = Mine(session, ctx.Notifications).FirstOrDefault(x => x.NotificationId == id);
            if (n == null) return NotFound();

            if (n.Status != NotificationStatus.Open) return Problems("This notice was already handled.");
            if (n.Type == NotificationType.VoidRequested) return Problems("Approve or reject this void request instead.");

            new LapseService(ctx, session).Close(n, NotificationStatus.Dismissed);
            ctx.SaveChanges();
            return NoContent();
        }

        // POST api/notifications/check   (look for late payments now; returns how many new notices were raised)
        [HttpPost("check")]
        public ActionResult<int> Check()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new LapseService(ctx, session).Check();
        }

        private BadRequestObjectResult Problems(string message)
        {
            return BadRequest(new { Errors = new List<string> { message } });
        }

        // Fills in the names for the screen and removes the navigation properties
        private static Notification ForScreen(Notification n)
        {
            n.CustomerName = n.Customer?.Name ?? "";
            n.ResolvedByName = n.ResolvedBy?.FullName;

            n.Customer = null;
            n.Retainer = null;
            n.ResolvedBy = null;
            n.Recipient = null;
            n.Payment = null;
            return n;
        }
    }
}