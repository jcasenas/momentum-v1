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

        public DateTime StartDate { get; set; } = DateTime.UtcNow.Date;

        public DateTime? EndDate { get; set; }    // null = ongoing

        public RetainerStatus Status { get; set; } = RetainerStatus.Active;

        public bool IsArchived { get; set; }      // archived retainers are hidden, never deleted

        public Customer? Customer { get; set; }

        public RetainerTier? Tier { get; set; }

        public Promotion? Promotion { get; set; }
    }
}