using System;
using System.Collections.Generic;
using System.Text;

namespace MomentumCRM.domain.entities
{
    // A discount for retainers: a percentage off for a date range, for one tier or for every tier
    public class Promotion : SyncEntity
    {
        public int PromotionId { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal PercentOff { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int? RetainerTierId { get; set; }    // null = every tier

        public bool IsActive { get; set; } = true;

        public RetainerTier? Tier { get; set; }
    }
}