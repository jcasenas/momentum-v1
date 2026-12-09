using System;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.dtos
{
    public class RetainerDto
    {
        public int RetainerId { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public int RetainerTierId { get; set; }

        public string TierName { get; set; } = string.Empty;

        public decimal MonthlyFee { get; set; }

        public int? PromotionId { get; set; }

        public string? PromotionName { get; set; }

        public decimal? PercentOff { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public RetainerStatus Status { get; set; } = RetainerStatus.Active;

        public bool IsArchived { get; set; }
    }
}