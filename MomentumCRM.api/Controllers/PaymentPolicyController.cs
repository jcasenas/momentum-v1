using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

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
        public ActionResult<PaymentPolicyDto> Get()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new PaymentPolicyService(ctx).Get();
        }

        // PUT api/payment-policy
        [HttpPut]
        public IActionResult Save(PaymentPolicyDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            new PaymentPolicyService(ctx).Save(dto, errors);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // GET api/payment-policy/overdue?branchId=2   (a Manager only sees their own branch)
        [HttpGet("overdue")]
        public ActionResult<List<OverdueDto>> Overdue(int? branchId)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            int? branch = session.Role == Role.Admin ? branchId : session.BranchId;
            return new LapseService(ctx, session).Overdue(branch);
        }
    }
}
