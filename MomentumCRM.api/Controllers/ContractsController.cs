using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager can read (a Manager only sees contracts of their own branch).
    // Only Admin can add, update or archive contracts.
    [ApiController]
    [Authorize]
    [Route("api/contracts")]
    public class ContractsController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public ContractsController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/contracts?branchId=2
        [HttpGet]
        public ActionResult<List<ContractDto>> List(int? branchId, bool archived = false)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new AgreementService(ctx, session).Contracts(branchId, archived);
        }

        // POST api/contracts   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(ContractDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            int? id = new AgreementService(ctx, session).AddContract(dto, errors);
            if (id == null) return BadRequest(new ErrorResponse { Errors = errors });
            return id.Value;
        }

        // PUT api/contracts/7
        [HttpPut("{id}")]
        public IActionResult Update(int id, ContractDto dto)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new AgreementService(ctx, session).UpdateContract(id, dto, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }

        // PUT api/contracts/5/archive?archived=true   (archived=false restores it)
        [HttpPut("{id}/archive")]
        public IActionResult Archive(int id, bool archived = true)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var errors = new List<string>();
            if (!new AgreementService(ctx, session).SetContractArchived(id, archived, errors)) return NotFound();
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });
            return NoContent();
        }
    }
}