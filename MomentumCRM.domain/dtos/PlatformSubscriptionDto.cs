using System;

namespace MomentumCRM.domain.dtos
{
    // One subscription period of one agency, for the Super Admin. Only the current one can be renewed, changed or cancelled.
    public class PlatformSubscriptionDto
    {
        public int SubscriptionId { get; set; }

        public int CompanyId { get; set; }

        public string AgencyName { get; set; } = string.Empty;

        public string AgencyCode { get; set; } = string.Empty;

        public int PlanId { get; set; }

        public string PlanName { get; set; } = string.Empty;

        public decimal MonthlyFee { get; set; }

        public int MaxUsers { get; set; }

        public int MaxBranches { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; } = string.Empty;      // Active, Expired, Cancelled

        public bool IsCurrent { get; set; }                       // the agency's latest period

        public int DaysLeft { get; set; }
    }

    public class ChangePlanRequest
    {
        public int PlanId { get; set; }
    }
}