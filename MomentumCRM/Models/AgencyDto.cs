using System;

namespace MomentumCRM.Models
{
    // Status is text: "Active", "Expired", "Cancelled". Usage is null when the agency's database can't be reached.
    public class AgencyDto
    {
        public int CompanyId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ServerName { get; set; }
        public string DatabaseName { get; set; }
        public string PlanName { get; set; }
        public int MaxUsers { get; set; }
        public int MaxBranches { get; set; }
        public string SubscriptionStatus { get; set; }
        public DateTime? SubscriptionEnd { get; set; }
        public int? UsersUsed { get; set; }
        public int? BranchesUsed { get; set; }
    }

    public class PlanDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal MonthlyFee { get; set; }
        public int MaxUsers { get; set; }
        public int MaxBranches { get; set; }
        public bool HasBusinessIntelligence { get; set; }
        public bool IsActive { get; set; }
        public bool IsArchived { get; set; }
        public int AgenciesUsing { get; set; }

        // So a ComboBox shows "Multi-Branch (30 users, up to 5 branches)"
        public override string ToString()
        {
            return Name + " (" + MaxUsers + " users, " + (MaxBranches == 0 ? "no branches" : "up to " + MaxBranches + " branches")
                 + (HasBusinessIntelligence ? ", with BI" : ", no BI") + ")";
        }
    }
}