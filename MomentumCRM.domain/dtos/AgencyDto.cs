using System;

namespace MomentumCRM.domain.dtos
{
    // One row of the Super Admin's Agencies list
    public class AgencyDto
    {
        public int CompanyId { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Country { get; set; } = "PH";

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public string ServerName { get; set; } = string.Empty;

        public string DatabaseName { get; set; } = string.Empty;

        public string PlanName { get; set; } = string.Empty;

        public int MaxUsers { get; set; }

        public int MaxBranches { get; set; }

        public string SubscriptionStatus { get; set; } = string.Empty;

        public DateTime? SubscriptionEnd { get; set; }

        public int? UsersUsed { get; set; }          // null when the agency's database can't be reached

        public int? BranchesUsed { get; set; }
    }

    // What the Super Admin enters to create an agency. The first Admin gets the username "<code>.admin".
    public class AgencyCreateRequest
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Country { get; set; } = "PH";     // ISO code, for example PH

        // Paste the full connection string (MonsterASP shows it on the database page). If given, the server and
        // database name are read from it. If not, ServerName and DatabaseName plus the API settings are used.
        public string? ConnectionString { get; set; }

        public string ServerName { get; set; } = string.Empty;

        public string DatabaseName { get; set; } = string.Empty;

        public int PlanId { get; set; }

        public string AdminFullName { get; set; } = string.Empty;

        public string AdminPassword { get; set; } = string.Empty;
    }

    // What the Super Admin can change on an existing agency. The code never changes.
    public class AgencyUpdateRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Country { get; set; } = "PH";
    }

    public class PlanDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal MonthlyFee { get; set; }

        public int MaxUsers { get; set; }

        public int MaxBranches { get; set; }

        public bool HasBusinessIntelligence { get; set; } = true;

        public bool IsActive { get; set; } = true;

        public bool IsArchived { get; set; }

        public int AgenciesUsing { get; set; }      // how many subscriptions use this plan
    }
}