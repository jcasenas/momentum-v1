using System;
using System.Collections.Generic;
using System.Text;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // A signed agreement. A renewal is a new version; the previous Active version becomes Expired.
    public class Contract : SyncEntity
    {
        public int ContractId { get; set; }

        public int CustomerId { get; set; }

        public int Version { get; set; } = 1;

        public DateTime SignedDate { get; set; } = DateTime.UtcNow.Date;

        public DateTime ExpiryDate { get; set; }

        public ContractStatus Status { get; set; } = ContractStatus.Active;

        public bool IsArchived { get; set; }      // archived contracts are hidden, never deleted

        public Customer? Customer { get; set; }

        // Screen-only field, filled in by the API. Not saved (ignored in TenantCrmDbContext).
        public string? CustomerName { get; set; }
    }
}