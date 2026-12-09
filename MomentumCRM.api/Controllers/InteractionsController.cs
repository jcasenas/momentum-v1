using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // {kind} in the route is Inquiry, Complaint or Feedback.
    // Every action opens the database of the tenant named in the login token.
    // Records are archived, never deleted.
    [ApiController]
    [Authorize]
    [Route("api/interactions")]
    public class InteractionsController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public InteractionsController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/interactions/Complaint?branchId=2&archived=false
        [HttpGet("{kind}")]
        public ActionResult<List<InteractionDto>> List(InteractionKind kind, int? branchId, bool archived = false)
        {
            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new InteractionService(ctx, session).List(kind, branchId, archived);
        }

        // GET api/interactions/Complaint/customers
        [HttpGet("{kind}/customers")]
        public ActionResult<List<CustomerOptionDto>> Customers(InteractionKind kind)
        {
            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new InteractionService(ctx, session).GetCustomerOptions(kind);
        }

        // POST api/interactions/Complaint   (returns the new id)
        [HttpPost("{kind}")]
        public ActionResult<int> Add(InteractionKind kind, InteractionDto dto)
        {
            var errors = InteractionRules.Validate(kind, dto);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new InteractionService(ctx, session).Add(kind, dto);
        }

        // PUT api/interactions/Complaint/12   (Staff: only their own records)
        [HttpPut("{kind}/{id}")]
        public IActionResult Update(InteractionKind kind, int id, InteractionDto dto)
        {
            var errors = InteractionRules.Validate(kind, dto);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            if (!new InteractionService(ctx, session).Update(id, dto, out bool forbidden))
                return forbidden ? Forbid() : NotFound();
            return NoContent();
        }

        // PUT api/interactions/Complaint/12/archive?archived=true   (archived=false restores it)
        [HttpPut("{kind}/{id}/archive")]
        public IActionResult Archive(InteractionKind kind, int id, bool archived = true)
        {
            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            if (!new InteractionService(ctx, session).SetArchived(id, archived, out bool forbidden))
                return forbidden ? Forbid() : NotFound();
            return NoContent();
        }
    }
}