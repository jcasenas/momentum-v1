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
    }
}