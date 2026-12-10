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
    // The payment policy: Admin and Manager can read it and see what is overdue; only Admin can change it.
    [ApiController]
    [Authorize]
    [Route("api/payment-policy")]
    public class PaymentPolicyController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public PaymentPolicyController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/payment-policy
        [HttpGet]
        public ActionResult<PaymentPolicy> Get()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var p = new LapseService(ctx).GetPolicy();
            return new PaymentPolicy { ReminderAfterDays = p.ReminderAfterDays, PauseAfterDays = p.PauseAfterDays, TerminateAfterDays = p.TerminateAfterDays };
        }

        // PUT api/payment-policy
        [HttpPut]
        public IActionResult Save(PaymentPolicy request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            var errors = PaymentPolicyRules.Validate(request);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);

            // A tenant has one row. It is created the first time the Admin saves.
            var row = ctx.PaymentPolicies.OrderByDescending(p => p.UpdatedAt).FirstOrDefault();
            if (row == null)
            {
                row = new PaymentPolicy();
                ctx.PaymentPolicies.Add(row);
            }

            row.ReminderAfterDays = request.ReminderAfterDays;
            row.PauseAfterDays = request.PauseAfterDays;
            row.TerminateAfterDays = request.TerminateAfterDays;
            LapseService.Touch(row);
            ctx.SaveChanges();
            return NoContent();
        }

        // GET api/payment-policy/overdue?branchId=2   (late payments as Pending rows with DaysOverdue, Stage and IsLapsePaused; a Manager only sees their own branch)
        [HttpGet("overdue")]
        public ActionResult<List<Payment>> Overdue(int? branchId)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var lapse = new LapseService(ctx, session);
            int? branch = session.Role == Role.Admin ? branchId : session.BranchId;
            PaymentPolicy policy = lapse.GetPolicy();

            return lapse.FindOverdue(branch, null)
                .Select(i => new Payment
                {
                    PaymentId = 0,
                    CustomerId = i.Retainer.CustomerId,
                    CustomerName = i.Retainer.Customer?.Name ?? "",
                    RetainerId = i.Retainer.RetainerId,
                    ForMonth = i.ForMonth,
                    Amount = LapseService.Expected(i.Retainer),
                    Status = PaymentStatus.Pending,
                    DaysOverdue = i.DaysOverdue,
                    Stage = LapseService.StageOf(i.DaysOverdue, policy),
                    IsLapsePaused = i.Retainer.Status == RetainerStatus.Paused
                })
                .OrderByDescending(o => o.DaysOverdue)
                .ToList();
        }
    }
}