using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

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
        public ActionResult<List<Contract>> List(int? branchId, bool archived = false)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new AgreementRepository(ctx);
            var scope = new AgreementScope(session, repo);
            return repo.GetContracts(scope.Branch(branchId), archived).Select(ForScreen).ToList();
        }

        // POST api/contracts   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(Contract x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new AgreementRepository(ctx);
            var scope = new AgreementScope(session, repo);

            var errors = Problems(scope, x);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            // Adding an Active contract is a renewal: the previous Active version becomes Expired
            if (x.Status == ContractStatus.Active)
                repo.ExpireOtherActiveContracts(x.CustomerId, 0);

            return repo.AddContract(new Contract
            {
                CustomerId = x.CustomerId,
                Version = repo.NextVersion(x.CustomerId),
                SignedDate = x.SignedDate.Date,
                ExpiryDate = x.ExpiryDate.Date,
                Status = x.Status
            });
        }

        // PUT api/contracts/7
        [HttpPut("{id}")]
        public IActionResult Update(int id, Contract x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new AgreementRepository(ctx);
            var scope = new AgreementScope(session, repo);

            var c = repo.FindContract(id);
            if (c == null || !scope.InScope(c.Customer)) return NotFound();

            var errors = Problems(scope, x);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            if (c.CustomerId != x.CustomerId)
                c.Version = repo.NextVersion(x.CustomerId);   // moved to another customer: next free version there

            c.CustomerId = x.CustomerId;
            c.SignedDate = x.SignedDate.Date;
            c.ExpiryDate = x.ExpiryDate.Date;
            c.Status = x.Status;
            c.UpdatedAt = DateTime.UtcNow;
            c.IsSynced = false;

            if (x.Status == ContractStatus.Active)
                repo.ExpireOtherActiveContracts(x.CustomerId, id);

            repo.Save();
            return NoContent();
        }

        // PUT api/contracts/5/archive?archived=true   (archived=false restores it)
        // Contracts are never removed: archiving hides them, restoring brings them back.
        [HttpPut("{id}/archive")]
        public IActionResult Archive(int id, bool archived = true)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new AgreementRepository(ctx);
            var scope = new AgreementScope(session, repo);

            var c = repo.FindContract(id);
            if (c == null || !scope.InScope(c.Customer)) return NotFound();

            if (!archived && c.Status == ContractStatus.Active && repo.HasActiveContract(c.CustomerId, id))
                return BadRequest(new ErrorResponse { Errors = new List<string> { "This customer already has an active contract. Expire or archive it first." } });

            c.IsArchived = archived;
            c.UpdatedAt = DateTime.UtcNow;
            c.IsSynced = false;
            repo.Save();
            return NoContent();
        }

        private static List<string> Problems(AgreementScope scope, Contract x)
        {
            var errors = AgreementRules.ValidateContract(x);
            if (errors.Count == 0) scope.CheckCustomer(x.CustomerId, errors);
            return errors;
        }

        // Customer name for the screen; navigation properties are cleared so nothing else leaves the server
        private static Contract ForScreen(Contract c)
        {
            c.CustomerName = c.Customer?.Name ?? "";
            c.Customer = null;
            return c;
        }
    }
}