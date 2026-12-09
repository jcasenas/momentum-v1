using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.services
{
    // Promotions for the logged-in user's tenant. Only the controller's Admin check allows changes.
    public class PromotionService
    {
        private readonly PromotionRepository _promotions;

        public PromotionService(TenantCrmDbContext ctx)
        {
            _promotions = new PromotionRepository(ctx);
        }

        public List<PromotionDto> List(bool activeOnly)
        {
            return _promotions.GetAll(activeOnly).Select(ToDto).ToList();
        }

        public int? Add(PromotionDto dto, List<string> errors)
        {
            Check(dto, errors);
            if (errors.Count > 0) return null;

            return _promotions.Add(new Promotion
            {
                Name = dto.Name.Trim(),
                PercentOff = dto.PercentOff,
                StartDate = dto.StartDate.Date,
                EndDate = dto.EndDate.Date,
                RetainerTierId = dto.RetainerTierId,
                IsActive = dto.IsActive
            });
        }

        // false = not found. Validation problems go to errors.
        public bool Update(int promotionId, PromotionDto dto, List<string> errors)
        {
            var p = _promotions.Find(promotionId);
            if (p == null) return false;

            Check(dto, errors);
            if (errors.Count > 0) return true;

            p.Name = dto.Name.Trim();
            p.PercentOff = dto.PercentOff;
            p.StartDate = dto.StartDate.Date;
            p.EndDate = dto.EndDate.Date;
            p.RetainerTierId = dto.RetainerTierId;
            p.IsActive = dto.IsActive;
            _promotions.Save();
            return true;
        }

        // The on/off switch in the table
        public bool SetActive(int promotionId, bool isActive)
        {
            var p = _promotions.Find(promotionId);
            if (p == null) return false;

            p.IsActive = isActive;
            _promotions.Save();
            return true;
        }

        public DeleteResult Delete(int promotionId)
        {
            var p = _promotions.Find(promotionId);
            if (p == null) return DeleteResult.NotFound;
            if (_promotions.InUse(promotionId)) return DeleteResult.InUse;

            _promotions.Remove(p);
            return DeleteResult.Deleted;
        }

        private void Check(PromotionDto dto, List<string> errors)
        {
            errors.AddRange(AgreementRules.ValidatePromotion(dto));
            if (errors.Count == 0 && dto.RetainerTierId != null && _promotions.FindTier(dto.RetainerTierId.Value) == null)
                errors.Add("Select a valid tier, or choose all tiers.");
        }

        private static PromotionDto ToDto(Promotion p)
        {
            return new PromotionDto
            {
                PromotionId = p.PromotionId,
                Name = p.Name,
                PercentOff = p.PercentOff,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                RetainerTierId = p.RetainerTierId,
                TierName = p.Tier?.Name,
                IsActive = p.IsActive
            };
        }
    }
}