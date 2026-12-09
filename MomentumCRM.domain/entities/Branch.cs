using System;
using System.Collections.Generic;
using System.Text;

namespace MomentumCRM.domain.entities
{
    // Tenant database. Only Tenant C uses branches.
    public class Branch : SyncEntity
    {
        public int BranchId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Location { get; set; }

        public bool IsActive { get; set; } = true;
    }
}