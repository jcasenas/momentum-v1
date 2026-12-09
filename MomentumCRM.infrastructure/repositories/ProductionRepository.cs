using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.infrastructure.repositories
{
    // Data access for deliverables. The workflow rules live in the API service.
    public class ProductionRepository
    {
        private readonly TenantCrmDbContext _ctx;

        public ProductionRepository(TenantCrmDbContext ctx)
        {
            _ctx = ctx;
        }

        // READ: branchId limits it to a branch's customers; assignedTo limits it to one person's tasks. Both null = all.
        public List<Deliverable> GetAll(int? branchId, int? assignedTo)
        {
            IQueryable<Deliverable> query = _ctx.Deliverables
                .AsNoTracking()
                .Include(d => d.ContentRequest).ThenInclude(r => r!.Customer)
                .Include(d => d.Videographer)
                .Include(d => d.Editor)
                .Include(d => d.SocialMediaManager)
                .Include(d => d.Platforms);

            if (branchId != null)
                query = query.Where(d => d.ContentRequest != null && d.ContentRequest.Customer != null
                                      && d.ContentRequest.Customer.BranchId == branchId);

            if (assignedTo != null)
                query = query.Where(d => d.VideographerId == assignedTo || d.EditorId == assignedTo || d.SocialMediaManagerId == assignedTo);

            return query.OrderByDescending(d => d.UpdatedAt).ToList();
        }

        // Tracked, with its customer so the branch can be checked
        public Deliverable? Find(int deliverableId)
        {
            return _ctx.Deliverables
                .Include(d => d.ContentRequest).ThenInclude(r => r!.Customer)
                .Include(d => d.Platforms)
                .FirstOrDefault(d => d.DeliverableId == deliverableId);
        }

        public ContentRequest? FindRequest(int requestId)
        {
            return _ctx.ContentRequests.AsNoTracking().Include(r => r.Customer).FirstOrDefault(r => r.ContentRequestId == requestId);
        }

        public Employee? FindEmployee(int employeeId)
        {
            return _ctx.Employees.AsNoTracking().FirstOrDefault(e => e.EmployeeId == employeeId);
        }

        // Active Staff, for the team dropdowns
        public List<Employee> GetStaff()
        {
            return _ctx.Employees
                .AsNoTracking()
                .Where(e => e.Role == Role.Staff && e.IsActive)
                .OrderBy(e => e.FullName)
                .ToList();
        }

        public int Add(Deliverable deliverable)
        {
            _ctx.Deliverables.Add(deliverable);
            _ctx.SaveChanges();
            return deliverable.DeliverableId;
        }

        public void Remove(Deliverable deliverable)
        {
            _ctx.Deliverables.Remove(deliverable);
            _ctx.SaveChanges();
        }

        public void Save()
        {
            _ctx.SaveChanges();
        }
    }
}