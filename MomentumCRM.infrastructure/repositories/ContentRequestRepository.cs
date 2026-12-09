using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.infrastructure.repositories
{
    // Data access for content requests. The rules (who can change or review) live in the API service.
    public class ContentRequestRepository
    {
        private readonly TenantCrmDbContext _ctx;

        public ContentRequestRepository(TenantCrmDbContext ctx)
        {
            _ctx = ctx;
        }

        // READ: newest first. branchId null = every branch.
        public List<ContentRequest> GetAll(int? branchId)
        {
            IQueryable<ContentRequest> query = _ctx.ContentRequests
                .AsNoTracking()
                .Include(r => r.Customer)
                .Include(r => r.RequestedBy)
                .Include(r => r.ReviewedBy)
                .Include(r => r.Platforms);

            if (branchId != null)
                query = query.Where(r => r.Customer != null && r.Customer.BranchId == branchId);

            return query.OrderByDescending(r => r.CreatedAt).ToList();
        }

        public int CountPending(int? branchId)
        {
            IQueryable<ContentRequest> query = _ctx.ContentRequests
                .AsNoTracking()
                .Where(r => r.Status == ContentRequestStatus.Pending);

            if (branchId != null)
                query = query.Where(r => r.Customer != null && r.Customer.BranchId == branchId);

            return query.Count();
        }

        // Tracked, with its customer so the branch can be checked, and its suggested platforms
        public ContentRequest? Find(int requestId)
        {
            return _ctx.ContentRequests
                .Include(r => r.Customer)
                .Include(r => r.Platforms)
                .FirstOrDefault(r => r.ContentRequestId == requestId);
        }

        public Customer? FindCustomer(int customerId)
        {
            return _ctx.Customers.AsNoTracking().FirstOrDefault(c => c.CustomerId == customerId);
        }

        // Only Active customers can have content requests
        public List<CustomerOptionDto> GetActiveCustomers(int? branchId)
        {
            IQueryable<Customer> query = _ctx.Customers
                .AsNoTracking()
                .Where(c => c.Status == CustomerStatus.Active);

            if (branchId != null)
                query = query.Where(c => c.BranchId == branchId);

            return query
                .OrderBy(c => c.Name)
                .Select(c => new CustomerOptionDto { Id = c.CustomerId, Name = c.Name })
                .ToList();
        }

        public int Add(ContentRequest request)
        {
            _ctx.ContentRequests.Add(request);
            _ctx.SaveChanges();
            return request.ContentRequestId;
        }

        public void Save()
        {
            _ctx.SaveChanges();
        }
    }
}