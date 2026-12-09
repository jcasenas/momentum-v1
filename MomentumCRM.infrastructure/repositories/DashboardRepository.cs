using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.infrastructure.repositories
{
    // Counts and totals for the Dashboard. Every method takes a branch (null = every branch).
    public class DashboardRepository
    {
        private readonly TenantCrmDbContext _ctx;

        public DashboardRepository(TenantCrmDbContext ctx)
        {
            _ctx = ctx;
        }

        private IQueryable<Customer> Customers(int? branch)
        {
            IQueryable<Customer> q = _ctx.Customers.AsNoTracking();
            return branch != null ? q.Where(c => c.BranchId == branch) : q;
        }

        public int ActiveCustomers(int? branch)
        {
            return Customers(branch).Count(c => c.Status == CustomerStatus.Active);
        }

        public int NewCustomers(DateTime since, int? branch)
        {
            return Customers(branch).Count(c => c.DateAdded >= since);
        }

        public Dictionary<CustomerStatus, int> CustomerStatusCounts(int? branch)
        {
            return Customers(branch)
                .GroupBy(c => c.Status)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToList()
                .ToDictionary(x => x.Key, x => x.Count);
        }

        // Pending requests, optionally only those due by a date
        public int PendingRequests(int? branch, DateTime? dueBy)
        {
            IQueryable<ContentRequest> q = _ctx.ContentRequests.AsNoTracking().Where(r => r.Status == ContentRequestStatus.Pending);
            if (branch != null) q = q.Where(r => r.Customer != null && r.Customer.BranchId == branch);
            if (dueBy != null) q = q.Where(r => r.DueDate != null && r.DueDate <= dueBy);
            return q.Count();
        }

        // Interactions not Resolved yet. onlyOpen = those nobody has started on.
        public int OpenInteractions(int? branch, bool onlyOpen)
        {
            IQueryable<CustomerInteraction> q = _ctx.CustomerInteractions.AsNoTracking();
            q = onlyOpen ? q.Where(i => i.Status == InteractionStatus.Open) : q.Where(i => i.Status != InteractionStatus.Resolved);
            if (branch != null) q = q.Where(i => i.Customer != null && i.Customer.BranchId == branch);
            return q.Count();
        }

        private IQueryable<Contract> ExpiringQuery(DateTime from, DateTime to, int? branch)
        {
            IQueryable<Contract> q = _ctx.Contracts.AsNoTracking()
                .Where(c => c.Status == ContractStatus.Active && c.ExpiryDate >= from && c.ExpiryDate <= to);
            if (branch != null) q = q.Where(c => c.Customer != null && c.Customer.BranchId == branch);
            return q;
        }

        public int ContractsExpiring(DateTime from, DateTime to, int? branch)
        {
            return ExpiringQuery(from, to, branch).Count();
        }

        public List<Contract> ExpiringContracts(DateTime from, DateTime to, int? branch, int take)
        {
            return ExpiringQuery(from, to, branch).Include(c => c.Customer).OrderBy(c => c.ExpiryDate).Take(take).ToList();
        }

        private IQueryable<Deliverable> Deliverables(int? branch)
        {
            IQueryable<Deliverable> q = _ctx.Deliverables.AsNoTracking();
            if (branch != null)
                q = q.Where(d => d.ContentRequest != null && d.ContentRequest.Customer != null && d.ContentRequest.Customer.BranchId == branch);
            return q;
        }

        // When each deliverable since a date was created, to count them per week
        public List<DateTime> DeliverableDates(DateTime since, int? branch)
        {
            return Deliverables(branch).Where(d => d.CreatedAt >= since).Select(d => d.CreatedAt).ToList();
        }

        public Dictionary<Platform, int> PlatformCounts(DateTime since, int? branch)
        {
            // One count per platform a deliverable is posted on, so a video posted on three platforms counts three times
            IQueryable<DeliverablePlatform> q = _ctx.DeliverablePlatforms.AsNoTracking()
                .Where(p => p.Deliverable != null && p.Deliverable.CreatedAt >= since);
            if (branch != null)
                q = q.Where(p => p.Deliverable!.ContentRequest != null && p.Deliverable.ContentRequest.Customer != null
                    && p.Deliverable.ContentRequest.Customer.BranchId == branch);

            return q
                .GroupBy(p => p.Platform)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToList()
                .ToDictionary(x => x.Key, x => x.Count);
        }

        public Dictionary<DeliverableStatus, int> PipelineCounts(int? branch)
        {
            return Deliverables(branch)
                .GroupBy(d => d.Status)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToList()
                .ToDictionary(x => x.Key, x => x.Count);
        }

        // Paid amount per month since a month (voided payments don't count)
        public Dictionary<DateTime, decimal> PaidByMonth(DateTime fromMonth, int? branch)
        {
            IQueryable<Payment> q = _ctx.Payments.AsNoTracking().Where(p => p.Status == PaymentStatus.Paid && p.ForMonth >= fromMonth);
            if (branch != null)
                q = q.Where(p => p.Retainer != null && p.Retainer.Customer != null && p.Retainer.Customer.BranchId == branch);

            return q.GroupBy(p => p.ForMonth)
                .Select(g => new { g.Key, Total = g.Sum(p => p.Amount) })
                .ToList()
                .ToDictionary(x => x.Key, x => x.Total);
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