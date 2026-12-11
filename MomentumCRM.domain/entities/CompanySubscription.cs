using System;
using System.Collections.Generic;
using System.Text;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // Master database. One row per period an agency has a plan. The latest one is the current subscription.
    public class CompanySubscription
    {
        public int CompanySubscriptionId { get; set; }

        public int CompanyId { get; set; }

        public int SubscriptionPlanId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;

        public Company? Company { get; set; }

        public SubscriptionPlan? Plan { get; set; }

        // ---- Screen-only (ignored in MasterCrmDbContext, never saved) ----
        public string? AgencyName { get; set; }

        public string? AgencyCode { get; set; }

        public string? PlanName { get; set; }

        public decimal MonthlyFee { get; set; }

        public int MaxUsers { get; set; }

        public int MaxBranches { get; set; }

        public bool IsCurrent { get; set; }

        public int DaysLeft { get; set; }

        public int UsersUsed { get; set; }           // only filled in on the agency's own current period

        public int BranchesUsed { get; set; }
    }
}