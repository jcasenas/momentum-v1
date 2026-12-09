using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.services
{
    // Branch management for the agency Admin. The plan limits how many branches can be active.
    // Note: whether the app shows the Branch dropdown is decided at login, so the Admin logs in again
    // after adding the first branch or removing the last one.
    public class BranchService
    {
        private readonly UserSession _session;
        private readonly MasterCrmDbContext _master;
        private readonly BranchRepository _repo;

        public BranchService(TenantCrmDbContext ctx, MasterCrmDbContext master, UserSession session)
        {
            _session = session;
            _master = master;
            _repo = new BranchRepository(ctx);
        }

        // Every branch with how many people are in it
        public List<BranchDto> List()
        {
            var users = _repo.UserCounts();
            var customers = _repo.CustomerCounts();

            return _repo.GetAll().Select(b => new BranchDto
            {
                Id = b.BranchId,
                Name = b.Name,
                Location = b.Location,
                IsActive = b.IsActive,
                Users = users.TryGetValue(b.BranchId, out var u) ? u : 0,
                Customers = customers.TryGetValue(b.BranchId, out var c) ? c : 0
            }).ToList();
        }

        public int? Add(BranchDto dto, List<string> errors)
        {
            errors.AddRange(BranchRules.Validate(dto));
            if (errors.Count == 0 && _repo.NameTaken(dto.Name.Trim(), 0)) errors.Add("A branch with this name already exists.");
            if (errors.Count == 0 && dto.IsActive) CheckBranchLimit(errors);
            if (errors.Count > 0) return null;

            return _repo.Add(new Branch { Name = dto.Name.Trim(), Location = Clean(dto.Location), IsActive = dto.IsActive });
        }

        // false = not found
        public bool Update(int branchId, BranchDto dto, List<string> errors)
        {
            var branch = _repo.Find(branchId);
            if (branch == null) return false;

            errors.AddRange(BranchRules.Validate(dto));
            if (errors.Count == 0 && _repo.NameTaken(dto.Name.Trim(), branchId)) errors.Add("A branch with this name already exists.");

            // switching it back on uses up one of the plan's branches
            if (errors.Count == 0 && !branch.IsActive && dto.IsActive) CheckBranchLimit(errors);

            // switching it off must not leave people in a hidden branch
            if (errors.Count == 0 && branch.IsActive && !dto.IsActive)
            {
                int users = _repo.UserCounts().TryGetValue(branchId, out var u) ? u : 0;
                int customers = _repo.CustomerCounts().TryGetValue(branchId, out var c) ? c : 0;
                if (users > 0 || customers > 0)
                    errors.Add("Move its " + users + " active users and " + customers + " customers to another branch first.");
            }
            if (errors.Count > 0) return true;

            branch.Name = dto.Name.Trim();
            branch.Location = Clean(dto.Location);
            branch.IsActive = dto.IsActive;
            _repo.Save();
            return true;
        }

        // Only a branch nobody was ever put in. Otherwise deactivate it.
        public DeleteResult Delete(int branchId)
        {
            var branch = _repo.Find(branchId);
            if (branch == null) return DeleteResult.NotFound;
            if (_repo.HasPeople(branchId)) return DeleteResult.InUse;

            _repo.Remove(branch);
            return DeleteResult.Deleted;
        }

        // The agency's plan allows a number of active branches (0 = none)
        private void CheckBranchLimit(List<string> errors)
        {
            var subscription = _master.CompanySubscriptions
                .AsNoTracking()
                .Include(s => s.Plan)
                .Where(s => s.CompanyId == _session.CompanyId && s.Status == SubscriptionStatus.Active)
                .OrderByDescending(s => s.StartDate)
                .FirstOrDefault();

            var plan = subscription?.Plan;
            if (plan == null) return;

            if (plan.MaxBranches == 0)
                errors.Add("Your " + plan.Name + " plan doesn't include branches. Ask for a plan with branches first.");
            else if (_repo.ActiveCount() >= plan.MaxBranches)
                errors.Add("Your " + plan.Name + " plan allows up to " + plan.MaxBranches + " active branches.");
        }

        private static string? Clean(string? text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }
    }
}