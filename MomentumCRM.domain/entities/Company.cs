using System;
using System.Collections.Generic;
using System.Text;

namespace MomentumCRM.domain.entities
{
    public class Company
    {
        public int CompanyId { get; set; }

        public string CompanyCode { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;

        public string Country { get; set; } = "PH";     // ISO code. Decides the mobile number format for the whole agency.

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ---- Screen-only (ignored in MasterCrmDbContext, never saved). The Agencies list fills these in. ----
        public string? ServerName { get; set; }

        public string? DatabaseName { get; set; }

        public string? PlanName { get; set; }

        public int MaxUsers { get; set; }

        public int MaxBranches { get; set; }

        public string? SubscriptionStatus { get; set; }

        public DateTime? SubscriptionEnd { get; set; }

        public int? UsersUsed { get; set; }          // null when the agency's database can't be reached

        public int? BranchesUsed { get; set; }

        // ---- Screen-only, used when creating an agency. Never saved here and never sent back. ----
        public string? ConnectionString { get; set; }

        public int PlanId { get; set; }

        public string? AdminFullName { get; set; }

        public string? AdminPassword { get; set; }
    }
}