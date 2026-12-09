using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager can see and record payments.
    // Voiding: an Admin voids at once (with a reason). A Manager can only ask, and the Admin approves or rejects.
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

        // GET api/payments?branchId=2
        [HttpGet]
        public ActionResult<PaymentLedgerDto> Ledger(int? branchId)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new PaymentService(ctx, session).Ledger(branchId);
        }

        // GET api/payments/retainers
        [HttpGet("retainers")]
        public ActionResult<List<RetainerOptionDto>> Retainers()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new PaymentService(ctx, session).RetainerOptions();
        }

        // POST api/payments   (returns the new id)
        [HttpPost]
        public ActionResult<int> Record(PaymentDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            int? id = new PaymentService(ctx, session).Record(dto, errors);
            if (id == null) return BadRequest(new ErrorResponse { Errors = errors });
            return id.Value;
        }

        // PUT api/payments/12/void   { "reason": "..." }   (Admin: voids it now)
        [HttpPut("{id}/void")]
        public IActionResult Void(int id, VoidReasonDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            return Run(session, svc => (svc, errors) => svc.Void(id, dto.Reason, errors));
        }

        // PUT api/payments/12/void-request   { "reason": "..." }   (Manager: asks the Admin)
        [HttpPut("{id}/void-request")]
        public IActionResult RequestVoid(int id, VoidReasonDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Manager) return Forbid();

            return Run(session, svc => (svc, errors) => svc.RequestVoid(id, dto.Reason, errors));
        }

        // PUT api/payments/12/void-request/approve   (Admin)
        [HttpPut("{id}/void-request/approve")]
        public IActionResult ApproveVoid(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            return Run(session, svc => (svc, errors) => svc.ApproveVoid(id, errors));
        }

        // PUT api/payments/12/void-request/reject   { "reason": "..." }   (Admin)
        [HttpPut("{id}/void-request/reject")]
        public IActionResult RejectVoid(int id, VoidReasonDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            return Run(session, svc => (svc, errors) => svc.RejectVoid(id, dto.Reason, errors));
        }

        // Runs one of the service's void actions: false = not found, errors = a rule was broken
        private IActionResult Run(UserSession session, Func<PaymentService, Func<PaymentService, List<string>, bool>> pick)
        {
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var service = new PaymentService(ctx, session);
            var errors = new List<string>();
            if (!pick(service)(service, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }
    }
}