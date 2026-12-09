using System;

namespace MomentumCRM.Models
{
    // Status is text: "Active", "Expired", "Cancelled"
    public class PlatformSubscriptionDto
    {
        public int SubscriptionId { get; set; }
        public int CompanyId { get; set; }
        public string AgencyName { get; set; }
        public string AgencyCode { get; set; }
        public int PlanId { get; set; }
        public string PlanName { get; set; }
        public decimal MonthlyFee { get; set; }
        public int MaxUsers { get; set; }
        public int MaxBranches { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public bool IsCurrent { get; set; }
        public int DaysLeft { get; set; }
    }
}