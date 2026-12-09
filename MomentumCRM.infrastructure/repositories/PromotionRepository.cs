using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.infrastructure.data;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.infrastructure.repositories
{
    public class PromotionRepository
    {
        private readonly TenantCrmDbContext _ctx;

        public PromotionRepository(TenantCrmDbContext ctx)
        {
            _ctx = ctx;
        }

        public List<Promotion> GetAll(bool activeOnly)
        {
            IQueryable<Promotion> query = _ctx.Promotions.AsNoTracking().Include(p => p.Tier);
            if (activeOnly) query = query.Where(p => p.IsActive);
            return query.OrderByDescending(p => p.StartDate).ToList();
        }

        // Tracked, so changes are saved by Save()
        public Promotion? Find(int promotionId)
        {
            return _ctx.Promotions.Find(promotionId);
        }

        public RetainerTier? FindTier(int tierId)
        {
            return _ctx.RetainerTiers.AsNoTracking().FirstOrDefault(t => t.RetainerTierId == tierId);
        }

        public bool InUse(int promotionId)
        {
            return _ctx.Retainers.Any(r => r.PromotionId == promotionId);
        }

        public int Add(Promotion promotion)
        {
            _ctx.Promotions.Add(promotion);
            _ctx.SaveChanges();
            return promotion.PromotionId;
        }

        public void Remove(Promotion promotion)
        {
            _ctx.Promotions.Remove(promotion);
            _ctx.SaveChanges();
        }

        public void Save()
        {
            _ctx.SaveChanges();
        }
    }
}