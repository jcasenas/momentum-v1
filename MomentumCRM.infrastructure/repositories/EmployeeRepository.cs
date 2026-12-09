using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.infrastructure.repositories
{
    // Employees in one tenant database. The login itself (username, password) is in the Master database.
    public class EmployeeRepository
    {
        private readonly TenantCrmDbContext _ctx;

        public EmployeeRepository(TenantCrmDbContext ctx)
        {
            _ctx = ctx;
        }

        public List<Employee> GetAll()
        {
            return _ctx.Employees
                .AsNoTracking()
                .Include(e => e.Branch)
                .OrderBy(e => e.FullName)
                .ToList();
        }

        // Tracked, so changes are saved by Save()
        public Employee? Find(int employeeId)
        {
            return _ctx.Employees.Find(employeeId);
        }

        public int Add(Employee employee)
        {
            _ctx.Employees.Add(employee);
            _ctx.SaveChanges();
            return employee.EmployeeId;
        }

        public void Remove(Employee employee)
        {
            _ctx.Employees.Remove(employee);
            _ctx.SaveChanges();
        }

        public void Save()
        {
            _ctx.SaveChanges();
        }

        public int CountActive()
        {
            return _ctx.Employees.Count(e => e.IsActive);
        }

        public bool AnotherActiveAdmin(int exceptEmployeeId)
        {
            return _ctx.Employees.Any(e => e.Role == Role.Admin && e.IsActive && e.EmployeeId != exceptEmployeeId);
        }

        // True when customers, interactions, resolutions or production work point at this employee, so they can't be deleted
        public bool HasHistory(int employeeId)
        {
            return _ctx.Customers.Any(c => c.ManagerId == employeeId)
                || _ctx.CustomerInteractions.Any(i => i.LoggedById == employeeId || i.ResolvedById == employeeId)
                || _ctx.Payments.Any(p => p.RecordedById == employeeId)
                || _ctx.ContentRequests.Any(r => r.RequestedById == employeeId || r.ReviewedById == employeeId)
                || _ctx.Deliverables.Any(d => d.VideographerId == employeeId || d.EditorId == employeeId || d.SocialMediaManagerId == employeeId);
        }

        public Branch? FindBranch(int branchId)
        {
            return _ctx.Branches.AsNoTracking().FirstOrDefault(b => b.BranchId == branchId && b.IsActive);
        }
    }
}