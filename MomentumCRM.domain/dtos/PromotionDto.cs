using System;

namespace MomentumCRM.domain.dtos
{
    public class PromotionDto
    {
        public int PromotionId { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal PercentOff { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int? RetainerTierId { get; set; }

        public string? TierName { get; set; }       // null = every tier

        public bool IsActive { get; set; } = true;
    }
}