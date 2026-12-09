using System;
using System.Collections.Generic;
using System.Text;

namespace MomentumCRM.domain.entities
{
    // Starter, Growth, Scale... what a customer pays per month and how many videos it covers
    public class RetainerTier : SyncEntity
    {
        public int RetainerTierId { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal MonthlyFee { get; set; }

        public int VideosPerMonth { get; set; }

        public bool IsActive { get; set; } = true;   // inactive tiers can't be chosen for new retainers

        public bool IsArchived { get; set; }         // archived tiers are hidden, never deleted
    }
}