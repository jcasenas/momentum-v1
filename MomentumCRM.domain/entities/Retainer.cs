using System;
using System.Collections.Generic;
using System.Text;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // A customer's monthly retainer: which tier, from when to when
    public class Retainer : SyncEntity
    {
        public int RetainerId { get; set; }

        public int CustomerId { get; set; }

        public int RetainerTierId { get; set; }

        public int? PromotionId { get; set; }     // optional discount

        // Why the promotion was offered: the Business Intelligence data behind it (set by Open Retention). Saved, max 300.
        public string? PromotionReason { get; set; }

        public DateTime StartDate { get; set; } = DateTime.UtcNow.Date;

        public DateTime? EndDate { get; set; }    // null = ongoing

        public RetainerStatus Status { get; set; } = RetainerStatus.Active;

        public bool IsArchived { get; set; }      // archived retainers are hidden, never deleted

        public Customer? Customer { get; set; }

        public RetainerTier? Tier { get; set; }

        public Promotion? Promotion { get; set; }

        // Screen-only fields, filled in by the API. Not saved (ignored in TenantCrmDbContext).
        public string? CustomerName { get; set; }

        public string? TierName { get; set; }

        public decimal MonthlyFee { get; set; }

        public string? PromotionName { get; set; }

        public decimal? PercentOff { get; set; }
    }
}