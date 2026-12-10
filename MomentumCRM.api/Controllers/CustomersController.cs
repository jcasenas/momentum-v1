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
    // Admin and Manager can read; only Admin can add, edit or archive. Customers are never deleted.
    // The logic lives here, over the repository. Every action opens the database of the tenant named in the login token.
    // Admin sees every branch. Managers only see customers of their own branch.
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

        private static int? EffectiveBranch(UserSession session, int? requestedBranchId)
        {
            return session.Role == Role.Admin ? requestedBranchId : session.BranchId;
        }

        private static bool InScope(UserSession session, Customer c)
        {
            return session.Role == Role.Admin || c.BranchId == session.BranchId;
        }

        // GET api/customers?branchId=2&archived=false
        [HttpGet]
        public ActionResult<List<Customer>> List(int? branchId, bool archived = false)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new CustomerRepository(ctx);

            var tiers = repo.GetActiveTierNames();
            var expiries = repo.GetContractExpiries();

            var list = repo.GetAll(EffectiveBranch(session, branchId), archived);

            // Managers don't see customers that have no manager assigned yet
            if (session.Role == Role.Manager)
                list = list.Where(c => c.ManagerId != null).ToList();

            foreach (var c in list)
            {
                c.TierName = tiers.TryGetValue(c.CustomerId, out var tier) ? tier : null;
                c.ContractExpiry = expiries.TryGetValue(c.CustomerId, out var expiry) ? expiry : null;
            }
            return list.Select(ForScreen).ToList();
        }

        // GET api/customers/options?includeProspects=false   (for the customer dropdowns on other screens; Prospects optional)
        [HttpGet("options")]
        public ActionResult<List<CustomerOptionDto>> Options(bool includeProspects)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new CustomerRepository(ctx).GetOptions(includeProspects, EffectiveBranch(session, null));
        }

        // GET api/customers/managers   (only EmployeeId, FullName and BranchId are filled)
        [HttpGet("managers")]
        public ActionResult<List<Employee>> Managers()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new CustomerRepository(ctx).GetManagers(EffectiveBranch(session, null))
                .Select(m => new Employee { EmployeeId = m.EmployeeId, FullName = m.FullName, BranchId = m.BranchId })
                .ToList();
        }

        // POST api/customers   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(Customer request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();  // Managers are read-only

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new CustomerRepository(ctx);

            var errors = Check(session, repo, request);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            var c = new Customer
            {
                Name = request.Name.Trim(),
                Email = Clean(request.Email),
                MobileNumber = Phone(session, request.MobileNumber),
                InternalNotes = Clean(request.InternalNotes),
                ContentType = request.ContentType,
                Status = request.Status,
                BranchId = request.BranchId,
                ManagerId = request.ManagerId,
                DateAdded = DateTime.UtcNow.Date
            };
            return repo.Add(c);
        }

        // PUT api/customers/12
        [HttpPut("{id}")]
        public IActionResult Update(int id, Customer request)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();  // Managers are read-only

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new CustomerRepository(ctx);

            var c = repo.Find(id);
            if (c == null || !InScope(session, c)) return NotFound();

            var errors = Check(session, repo, request);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            c.Name = request.Name.Trim();
            c.Email = Clean(request.Email);
            c.MobileNumber = Phone(session, request.MobileNumber);
            c.InternalNotes = Clean(request.InternalNotes);
            c.ContentType = request.ContentType;
            c.Status = request.Status;
            c.BranchId = request.BranchId;
            c.ManagerId = request.ManagerId;
            c.UpdatedAt = DateTime.UtcNow;
            c.IsSynced = false;
            repo.Save();
            return NoContent();
        }

        // PUT api/customers/12/archive?archived=true   (archived=false restores it)
        [HttpPut("{id}/archive")]
        public IActionResult Archive(int id, bool archived = true)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();  // Managers are read-only

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new CustomerRepository(ctx);

            var c = repo.Find(id);
            if (c == null || !InScope(session, c)) return NotFound();

            c.IsArchived = archived;
            c.UpdatedAt = DateTime.UtcNow;
            c.IsSynced = false;
            repo.Save();
            return NoContent();
        }

        // =============== helpers ===============
        private static List<string> Check(UserSession session, CustomerRepository repo, Customer request)
        {
            // A Manager can only create customers in their own branch
            if (session.Role != Role.Admin && session.BranchId != null)
                request.BranchId = session.BranchId;

            var errors = CustomerRules.Validate(request, session.BranchingEnabled, session.CountryCode);
            if (errors.Count > 0 || request.ManagerId == null) return errors;

            var manager = repo.FindEmployee(request.ManagerId.Value);
            if (manager == null || manager.Role != Role.Manager)
                errors.Add("Select a valid manager.");
            else if (session.BranchingEnabled && manager.BranchId != request.BranchId)
                errors.Add("The manager belongs to a different branch.");
            return errors;
        }

        // Saved the way the agency's country writes it ("+63 932 342 1028"). CustomerRules has already checked it.
        private static string? Phone(UserSession session, string? raw)
        {
            return PhoneFormats.TryNormalize(session.CountryCode, raw ?? "", out var formatted, out _) && formatted.Length > 0
                ? formatted
                : null;
        }

        private static string? Clean(string? s)
        {
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }

        // Fills in the names for the screen and removes the navigation properties, so nothing private leaves the server
        private static Customer ForScreen(Customer c)
        {
            c.BranchName = c.Branch?.Name;
            c.ManagerName = c.Manager?.FullName;
            c.Branch = null;
            c.Manager = null;
            return c;
        }
    }
}