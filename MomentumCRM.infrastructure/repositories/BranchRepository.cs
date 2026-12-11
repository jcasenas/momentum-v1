using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.infrastructure.repositories
{
    public class BranchRepository
    {
        private readonly TenantCrmDbContext _ctx;

        public BranchRepository(TenantCrmDbContext ctx)
        {
            _ctx = ctx;
        }

        // Every branch, active or not, for the Settings screen
        public List<Branch> GetAll()
        {
            return _ctx.Branches.AsNoTracking().OrderBy(b => b.Name).ToList();
        }

        // Tracked, to change it
        public Branch? Find(int branchId)
        {
            return _ctx.Branches.FirstOrDefault(b => b.BranchId == branchId);
        }

        public int ActiveCount()
        {
            return _ctx.Branches.Count(b => b.IsActive);
        }

        public bool NameTaken(string name, int exceptBranchId)
        {
            return _ctx.Branches.Any(b => b.Name == name && b.BranchId != exceptBranchId);
        }

        // Active users per branch
        public Dictionary<int, int> UserCounts()
        {
            return _ctx.Employees
                .AsNoTracking()
                .Where(e => e.IsActive && e.BranchId != null)
                .GroupBy(e => e.BranchId)
                .Select(g => new { Id = g.Key, Count = g.Count() })
                .ToList()
                .ToDictionary(x => x.Id!.Value, x => x.Count);
        }

        // Customers per branch (churned ones don't count)
        public Dictionary<int, int> CustomerCounts()
        {
            return _ctx.Customers
                .AsNoTracking()
                .Where(c => c.Status != CustomerStatus.Churned && c.BranchId != null)
                .GroupBy(c => c.BranchId)
                .Select(g => new { Id = g.Key, Count = g.Count() })
                .ToList()
                .ToDictionary(x => x.Id!.Value, x => x.Count);
        }

        // Anyone, active or not, ever put in the branch
        public bool HasPeople(int branchId)
        {
            return _ctx.Employees.Any(e => e.BranchId == branchId) || _ctx.Customers.Any(c => c.BranchId == branchId);
        }

        public int Add(Branch branch)
        {
            _ctx.Branches.Add(branch);
            _ctx.SaveChanges();
            return branch.BranchId;
        }

        public void Remove(Branch branch)
        {
            _ctx.Branches.Remove(branch);
            _ctx.SaveChanges();
        }

        public void Save()
        {
            _ctx.SaveChanges();
        }

        // Active branches (BranchId and Name only, for the dropdowns). onlyBranchId limits it to a single branch (for Managers and Staff).
        public List<Branch> GetActive(int? onlyBranchId)
        {
            IQueryable<Branch> query = _ctx.Branches.AsNoTracking().Where(b => b.IsActive);

            if (onlyBranchId != null)
                query = query.Where(b => b.BranchId == onlyBranchId);

            return query
                .OrderBy(b => b.Name)
                .Select(b => new Branch { BranchId = b.BranchId, Name = b.Name })
                .ToList();
        }
    }
}