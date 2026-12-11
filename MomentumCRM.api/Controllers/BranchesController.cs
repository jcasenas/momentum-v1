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
    // Everyone can read the branch list (for the dropdowns). Only Admin manages branches. The plan limits how many branches can be active.
    // Whether the app shows the Branch dropdown is decided at login, so the Admin logs in again
    // after adding the first branch or removing the last one.
    [ApiController]
    [Authorize]
    [Route("api/branches")]
    public class BranchesController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;
        private readonly MasterCrmDbContext _master;

        public BranchesController(TenantDbContextFactory tenants, MasterCrmDbContext master)
        {
            _tenants = tenants;
            _master = master;
        }

        // GET api/branches. Admin gets every active branch, everyone else only their own (BranchId and Name only).
        // GET api/branches?all=true is for the Settings screen (Admin): every branch with its counts.
        [HttpGet]
        public ActionResult<List<Branch>> List(bool all = false)
        {
            var session = TokenService.ReadSession(User);
            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new BranchRepository(ctx);

            if (all)
            {
                if (session.Role != Role.Admin) return Forbid();

                var users = repo.UserCounts();
                var customers = repo.CustomerCounts();
                var list = repo.GetAll();
                foreach (var b in list)
                {
                    b.UserCount = users.TryGetValue(b.BranchId, out var u) ? u : 0;
                    b.CustomerCount = customers.TryGetValue(b.BranchId, out var c) ? c : 0;
                }
                return list;
            }

            int? only = session.Role == Role.Admin ? null : session.BranchId;
            return repo.GetActive(only);
        }

        // POST api/branches   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(Branch x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new BranchRepository(ctx);

            var errors = BranchRules.Validate(x);
            if (errors.Count == 0 && repo.NameTaken(x.Name.Trim(), 0)) errors.Add("A branch with this name already exists.");
            if (errors.Count == 0 && x.IsActive) CheckBranchLimit(session, repo, errors);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            return repo.Add(new Branch { Name = x.Name.Trim(), Location = Clean(x.Location), IsActive = x.IsActive });
        }

        // PUT api/branches/3
        [HttpPut("{id}")]
        public IActionResult Update(int id, Branch x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new BranchRepository(ctx);

            var branch = repo.Find(id);
            if (branch == null) return NotFound();

            var errors = BranchRules.Validate(x);
            if (errors.Count == 0 && repo.NameTaken(x.Name.Trim(), id)) errors.Add("A branch with this name already exists.");

            // switching it back on uses up one of the plan's branches
            if (errors.Count == 0 && !branch.IsActive && x.IsActive) CheckBranchLimit(session, repo, errors);

            // switching it off must not leave people in a hidden branch
            if (errors.Count == 0 && branch.IsActive && !x.IsActive)
            {
                int users = repo.UserCounts().TryGetValue(id, out var u) ? u : 0;
                int customers = repo.CustomerCounts().TryGetValue(id, out var c) ? c : 0;
                if (users > 0 || customers > 0)
                    errors.Add("Move its " + users + " active users and " + customers + " customers to another branch first.");
            }
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            branch.Name = x.Name.Trim();
            branch.Location = Clean(x.Location);
            branch.IsActive = x.IsActive;
            repo.Save();
            return NoContent();
        }

        // DELETE api/branches/3   (only a branch nobody was ever put in; otherwise deactivate it)
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new BranchRepository(ctx);

            var branch = repo.Find(id);
            if (branch == null) return NotFound();

            if (repo.HasPeople(id))
                return Conflict(new ErrorResponse
                {
                    Errors = new List<string> { "This branch has had users or customers. Deactivate it instead of deleting it." }
                });

            repo.Remove(branch);
            return NoContent();
        }

        // The agency's plan allows a number of active branches (0 = none)
        private void CheckBranchLimit(UserSession session, BranchRepository repo, List<string> errors)
        {
            var subscription = _master.CompanySubscriptions
                .AsNoTracking()
                .Include(s => s.Plan)
                .Where(s => s.CompanyId == session.CompanyId && s.Status == SubscriptionStatus.Active)
                .OrderByDescending(s => s.StartDate)
                .FirstOrDefault();

            var plan = subscription?.Plan;
            if (plan == null) return;

            if (plan.MaxBranches == 0)
                errors.Add("Your " + plan.Name + " plan doesn't include branches. Ask for a plan with branches first.");
            else if (repo.ActiveCount() >= plan.MaxBranches)
                errors.Add("Your " + plan.Name + " plan allows up to " + plan.MaxBranches + " active branches.");
        }

        private static string? Clean(string? text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }
    }
}