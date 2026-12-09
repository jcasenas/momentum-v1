using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager can read; only Admin can add, edit or archive. Customers are never deleted. Every action opens the database of the tenant named in the login token.
    [ApiController]
    [Authorize]
    [Route("api/customers")]
    public class CustomersController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public CustomersController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/customers?branchId=2&archived=false
        [HttpGet]
        public ActionResult<List<CustomerDto>> List(int? branchId, bool archived = false)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new CustomerService(ctx, session).List(branchId, archived);
        }

        // GET api/customers/options?includeProspects=false
        [HttpGet("options")]
        public ActionResult<List<CustomerOptionDto>> Options(bool includeProspects)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new CustomerService(ctx, session).Options(includeProspects);
        }

        // GET api/customers/managers
        [HttpGet("managers")]
        public ActionResult<List<ManagerDto>> Managers()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new CustomerService(ctx, session).Managers();
        }

        // POST api/customers   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(CustomerDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();  // Managers are read-only

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            int? id = new CustomerService(ctx, session).Add(dto, errors);
            if (id == null) return BadRequest(new ErrorResponse { Errors = errors });
            return id.Value;
        }

        // PUT api/customers/12
        [HttpPut("{id}")]
        public IActionResult Update(int id, CustomerDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();  // Managers are read-only

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            bool found = new CustomerService(ctx, session).Update(id, dto, errors);
            if (!found) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // PUT api/customers/12/archive?archived=true   (archived=false restores it)
        [HttpPut("{id}/archive")]
        public IActionResult Archive(int id, bool archived = true)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();  // Managers are read-only

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            if (!new CustomerService(ctx, session).SetArchived(id, archived)) return NotFound();
            return NoContent();
        }
    }
}