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

        // Promotions are never deleted, so past retainers and offers keep their history.
        // Archived = switched off and hidden. It cannot be archived while an Active retainer uses it.
        public bool IsArchived { get; set; }

        public RetainerTier? Tier { get; set; }

        // Screen-only field, filled in by the API (null = every tier). Not saved (ignored in TenantCrmDbContext).
        public string? TierName { get; set; }

        // So a ComboBox shows "Summer Bundle (10% off)". Id 0 is the "(no promotion)" row.
        public override string ToString()
        {
            return PromotionId == 0 ? Name : Name + " (" + PercentOff.ToString("0.##") + "% off)";
        }
    }
}