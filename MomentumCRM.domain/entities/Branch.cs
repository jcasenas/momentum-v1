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

        // Screen-only counts for the Settings list, filled in by the API. Not saved (ignored in TenantCrmDbContext).
        public int UserCount { get; set; }          // active users in the branch

        public int CustomerCount { get; set; }      // customers in the branch who haven't churned

        // So a ComboBox shows the name
        public override string ToString()
        {
            return Name;
        }
    }
}