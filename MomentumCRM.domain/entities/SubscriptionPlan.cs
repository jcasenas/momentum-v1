namespace MomentumCRM.domain.entities
{
    // A plan agencies can subscribe to (stored in the Master database)
    public class SubscriptionPlan
    {
        public int SubscriptionPlanId { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal MonthlyFee { get; set; }

        public int MaxUsers { get; set; }

        public int MaxBranches { get; set; }          // 0 = no branches

        public bool HasBusinessIntelligence { get; set; } = true;   // Dashboard and Reports. Branching = MaxBranches above 0

        public bool IsActive { get; set; } = true;    // off = can't be given to new agencies

        public bool IsArchived { get; set; }          // archived plans are hidden, never deleted

        // Screen-only (ignored in MasterCrmDbContext, never saved): how many subscriptions use this plan
        public int AgenciesUsing { get; set; }

        // Read-only shortcuts for "does the plan include this?" (no setter, so they are never saved)
        public bool BusinessIntelligence => HasBusinessIntelligence;

        public bool Branching => MaxBranches > 0;

        // So a ComboBox shows "Multi-Branch (30 users, up to 5 branches, with BI)"
        public override string ToString()
        {
            return Name + " (" + MaxUsers + " users, " + (MaxBranches == 0 ? "no branches" : "up to " + MaxBranches + " branches")
                 + (HasBusinessIntelligence ? ", with BI" : ", no BI") + ")";
        }
    }
}