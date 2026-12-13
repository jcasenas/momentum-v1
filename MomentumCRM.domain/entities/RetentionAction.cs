using System;
using System.Collections.Generic;
using System.Text;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // One line of the customer actions history: a promotion offered to, or taken back from, a customer's retainer,
    // with the reason, who did it and when. Rows are only ever added, never changed or deleted.
    public class RetentionAction : SyncEntity
    {
        public int RetentionActionId { get; set; }

        public int CustomerId { get; set; }

        public int RetainerId { get; set; }

        public int? PromotionId { get; set; }

        public RetentionActionType ActionType { get; set; }

        // What the promotion was called and worth at the time (the promotion may be edited or archived later)
        public string PromotionName { get; set; } = string.Empty;

        public decimal PercentOff { get; set; }

        // Offered: the Business Intelligence data behind the offer. Removed: why it was taken back.
        public string Reason { get; set; } = string.Empty;

        public int PerformedById { get; set; }

        public DateTime PerformedAt { get; set; } = DateTime.UtcNow;

        public Customer? Customer { get; set; }

        public Employee? PerformedBy { get; set; }

        // Screen-only fields, filled in by the API. Not saved (ignored in TenantCrmDbContext).
        public string? CustomerName { get; set; }

        public string? PerformedByName { get; set; }
    }
}