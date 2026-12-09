using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.infrastructure.repositories
{
    // Data access for payments. The rules (one per month, void) live in the API service.
    public class PaymentRepository
    {
        private readonly TenantCrmDbContext _ctx;

        public PaymentRepository(TenantCrmDbContext ctx)
        {
            _ctx = ctx;
        }

        // Every saved payment, with who it is for. branchId null = every branch.
        public List<Payment> GetPayments(int? branchId)
        {
            IQueryable<Payment> query = _ctx.Payments
                .AsNoTracking()
                .Include(p => p.Retainer).ThenInclude(r => r!.Customer)
                .Include(p => p.Retainer).ThenInclude(r => r!.Tier)
                .Include(p => p.RecordedBy)
                .Include(p => p.VoidRequestedBy)
                .Include(p => p.VoidedBy);

            if (branchId != null)
                query = query.Where(p => p.Retainer != null && p.Retainer.Customer != null && p.Retainer.Customer.BranchId == branchId);

            return query
                .OrderByDescending(p => p.ForMonth)
                .ThenByDescending(p => p.PaymentId)
                .ToList();
        }

        // Active retainers, with what is needed to work out the amount due
        public List<Retainer> GetActiveRetainers(int? branchId)
        {
            IQueryable<Retainer> query = _ctx.Retainers
                .AsNoTracking()
                .Include(r => r.Customer)
                .Include(r => r.Tier)
                .Include(r => r.Promotion)
                .Where(r => r.Status == RetainerStatus.Active && !r.IsArchived);

            if (branchId != null)
                query = query.Where(r => r.Customer != null && r.Customer.BranchId == branchId);

            return query.OrderBy(r => r.Customer!.Name).ToList();
        }

        public Retainer? FindRetainer(int retainerId)
        {
            return _ctx.Retainers
                .AsNoTracking()
                .Include(r => r.Customer)
                .Include(r => r.Tier)
                .Include(r => r.Promotion)
                .FirstOrDefault(r => r.RetainerId == retainerId);
        }

        // A payment that is not voided already exists for this retainer and month
        public bool PaymentExists(int retainerId, DateTime forMonth)
        {
            return _ctx.Payments.Any(p => p.RetainerId == retainerId
                                       && p.ForMonth == forMonth
                                       && p.Status != PaymentStatus.Voided);
        }

        // A payment that is not voided already exists for this customer and month, on any of their retainers
        public bool CustomerPaymentExists(int customerId, DateTime forMonth)
        {
            return _ctx.Payments.Any(p => p.Retainer != null
                                       && p.Retainer.CustomerId == customerId
                                       && p.ForMonth == forMonth
                                       && p.Status != PaymentStatus.Voided);
        }

        // Tracked, with its customer so the branch can be checked
        public Payment? FindPayment(int paymentId)
        {
            return _ctx.Payments
                .Include(p => p.Retainer).ThenInclude(r => r!.Customer)
                .FirstOrDefault(p => p.PaymentId == paymentId);
        }

        public int Add(Payment payment)
        {
            _ctx.Payments.Add(payment);
            _ctx.SaveChanges();
            return payment.PaymentId;
        }

        public void Save()
        {
            _ctx.SaveChanges();
        }
    }
}