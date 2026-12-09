using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.infrastructure.repositories
{
    // Data access for retainer tiers, retainers and contracts.
    // The rules (one Active retainer per customer, renewals) live in the API service.
    public class AgreementRepository
    {
        private readonly TenantCrmDbContext _ctx;

        public AgreementRepository(TenantCrmDbContext ctx)
        {
            _ctx = ctx;
        }

        public void Save()
        {
            _ctx.SaveChanges();
        }

        public Customer? FindCustomer(int customerId)
        {
            return _ctx.Customers.AsNoTracking().FirstOrDefault(c => c.CustomerId == customerId);
        }

        // ---------- tiers ----------
        // archived false = the normal list, true = archived tiers only
        public List<RetainerTier> GetTiers(bool activeOnly, bool archived = false)
        {
            IQueryable<RetainerTier> query = _ctx.RetainerTiers.AsNoTracking().Where(t => t.IsArchived == archived);
            if (activeOnly) query = query.Where(t => t.IsActive);
            return query.OrderBy(t => t.MonthlyFee).ToList();
        }

        public RetainerTier? FindTier(int tierId)
        {
            return _ctx.RetainerTiers.Find(tierId);
        }

        public bool TierNameExists(string name, int exceptTierId)
        {
            return _ctx.RetainerTiers.Any(t => t.Name == name && t.RetainerTierId != exceptTierId);
        }

        public bool TierInUse(int tierId)
        {
            return _ctx.Retainers.Any(r => r.RetainerTierId == tierId);
        }

        public int AddTier(RetainerTier tier)
        {
            _ctx.RetainerTiers.Add(tier);
            _ctx.SaveChanges();
            return tier.RetainerTierId;
        }

        public void RemoveTier(RetainerTier tier)
        {
            _ctx.RetainerTiers.Remove(tier);
            _ctx.SaveChanges();
        }

        public Promotion? FindPromotion(int promotionId)
        {
            return _ctx.Promotions.AsNoTracking().Include(p => p.Tier).FirstOrDefault(p => p.PromotionId == promotionId);
        }

        // ---------- retainers ----------
        public List<Retainer> GetRetainers(int? branchId, bool archived = false)
        {
            IQueryable<Retainer> query = _ctx.Retainers
                .AsNoTracking()
                .Include(r => r.Customer)
                .Include(r => r.Tier)
                .Include(r => r.Promotion)
                .Where(r => r.IsArchived == archived);

            if (branchId != null)
                query = query.Where(r => r.Customer != null && r.Customer.BranchId == branchId);

            return query.OrderByDescending(r => r.StartDate).ToList();
        }

        // Tracked, with its customer so the branch can be checked
        public Retainer? FindRetainer(int retainerId)
        {
            return _ctx.Retainers.Include(r => r.Customer).FirstOrDefault(r => r.RetainerId == retainerId);
        }

        public bool HasActiveRetainer(int customerId, int exceptRetainerId)
        {
            return _ctx.Retainers.Any(r => r.CustomerId == customerId
                                        && r.Status == RetainerStatus.Active
                                        && !r.IsArchived
                                        && r.RetainerId != exceptRetainerId);
        }

        public int AddRetainer(Retainer retainer)
        {
            _ctx.Retainers.Add(retainer);
            _ctx.SaveChanges();
            return retainer.RetainerId;
        }

        public bool RetainerHasPayments(int retainerId)
        {
            return _ctx.Payments.Any(p => p.RetainerId == retainerId);
        }

        public void RemoveRetainer(Retainer retainer)
        {
            _ctx.Retainers.Remove(retainer);
            _ctx.SaveChanges();
        }

        // ---------- contracts ----------
        public List<Contract> GetContracts(int? branchId, bool archived = false)
        {
            IQueryable<Contract> query = _ctx.Contracts
                .AsNoTracking()
                .Include(c => c.Customer)
                .Where(c => c.IsArchived == archived);

            if (branchId != null)
                query = query.Where(c => c.Customer != null && c.Customer.BranchId == branchId);

            return query.OrderBy(c => c.ExpiryDate).ToList();
        }

        public Contract? FindContract(int contractId)
        {
            return _ctx.Contracts.Include(c => c.Customer).FirstOrDefault(c => c.ContractId == contractId);
        }

        public int NextVersion(int customerId)
        {
            int? highest = _ctx.Contracts.Where(c => c.CustomerId == customerId).Max(c => (int?)c.Version);
            return (highest ?? 0) + 1;
        }

        // A renewal: the other Active contracts of this customer become Expired (saved with the next Save)
        public void ExpireOtherActiveContracts(int customerId, int exceptContractId)
        {
            var others = _ctx.Contracts
                .Where(c => c.CustomerId == customerId && c.Status == ContractStatus.Active && !c.IsArchived && c.ContractId != exceptContractId)
                .ToList();

            foreach (var other in others)
            {
                other.Status = ContractStatus.Expired;
                other.UpdatedAt = System.DateTime.UtcNow;
                other.IsSynced = false;
            }
        }

        public bool HasActiveContract(int customerId, int exceptContractId)
        {
            return _ctx.Contracts.Any(c => c.CustomerId == customerId
                                        && c.Status == ContractStatus.Active
                                        && !c.IsArchived
                                        && c.ContractId != exceptContractId);
        }

        public int AddContract(Contract contract)
        {
            _ctx.Contracts.Add(contract);
            _ctx.SaveChanges();
            return contract.ContractId;
        }

        public void RemoveContract(Contract contract)
        {
            _ctx.Contracts.Remove(contract);
            _ctx.SaveChanges();
        }
    }
}