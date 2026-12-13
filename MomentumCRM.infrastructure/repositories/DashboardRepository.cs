using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.infrastructure.repositories
{
    // The records the Dashboard is worked out from. Every method takes a branch (null = every branch).
    // They return entities; the screen does the counting.
    public class DashboardRepository
    {
        private readonly TenantCrmDbContext _ctx;

        public DashboardRepository(TenantCrmDbContext ctx)
        {
            _ctx = ctx;
        }

        public List<Customer> Customers(int? branch)
        {
            IQueryable<Customer> q = _ctx.Customers.AsNoTracking();
            if (branch != null) q = q.Where(c => c.BranchId == branch);
            return q.ToList();
        }

        // Requests waiting for review
        public List<ContentRequest> PendingRequests(int? branch)
        {
            IQueryable<ContentRequest> q = _ctx.ContentRequests.AsNoTracking().Where(r => r.Status == ContentRequestStatus.Pending);
            if (branch != null) q = q.Where(r => r.Customer != null && r.Customer.BranchId == branch);
            return q.ToList();
        }

        // Interactions not Resolved yet
        public List<CustomerInteraction> OpenInteractions(int? branch)
        {
            IQueryable<CustomerInteraction> q = _ctx.CustomerInteractions.AsNoTracking().Where(i => i.Status != InteractionStatus.Resolved);
            if (branch != null) q = q.Where(i => i.Customer != null && i.Customer.BranchId == branch);
            return q.ToList();
        }

        // Active contracts ending in a date range, soonest first
        public List<Contract> ExpiringContracts(DateTime from, DateTime to, int? branch)
        {
            IQueryable<Contract> q = _ctx.Contracts.AsNoTracking().Include(c => c.Customer)
                .Where(c => c.Status == ContractStatus.Active && c.ExpiryDate >= from && c.ExpiryDate <= to);
            if (branch != null) q = q.Where(c => c.Customer != null && c.Customer.BranchId == branch);
            return q.OrderBy(c => c.ExpiryDate).ToList();
        }

        // Every deliverable with the platforms it is posted on
        public List<Deliverable> Deliverables(int? branch)
        {
            IQueryable<Deliverable> q = _ctx.Deliverables.AsNoTracking().Include(d => d.Platforms);
            if (branch != null)
                q = q.Where(d => d.ContentRequest != null && d.ContentRequest.Customer != null && d.ContentRequest.Customer.BranchId == branch);
            return q.ToList();
        }

        // Paid payments from a month on (voided payments don't count)
        public List<Payment> PaidPayments(DateTime fromMonth, int? branch)
        {
            IQueryable<Payment> q = _ctx.Payments.AsNoTracking().Where(p => p.Status == PaymentStatus.Paid && p.ForMonth >= fromMonth);
            if (branch != null)
                q = q.Where(p => p.Retainer != null && p.Retainer.Customer != null && p.Retainer.Customer.BranchId == branch);
            return q.ToList();
        }

        // Active retainers with their tier and promotion, to work out what they should bring in each month
        public List<Retainer> ActiveRetainers(int? branch)
        {
            IQueryable<Retainer> q = _ctx.Retainers.AsNoTracking()
                .Include(r => r.Tier)
                .Include(r => r.Promotion)
                .Where(r => r.Status == RetainerStatus.Active);
            if (branch != null) q = q.Where(r => r.Customer != null && r.Customer.BranchId == branch);
            return q.ToList();
        }
    }
}