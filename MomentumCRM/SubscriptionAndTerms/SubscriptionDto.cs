using System;
using System.Collections.Generic;

namespace MomentumCRM.Models
{
    public class SubscriptionDto
    {
        public bool HasSubscription { get; set; }
        public string PlanName { get; set; }
        public decimal MonthlyFee { get; set; }
        public int MaxUsers { get; set; }
        public int MaxBranches { get; set; }
        public int UsersUsed { get; set; }
        public int BranchesUsed { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int DaysLeft { get; set; }
        public string Status { get; set; }
        public List<SubscriptionHistoryDto> History { get; set; }
    }

    public class SubscriptionHistoryDto
    {
        public string PlanName { get; set; }
        public decimal MonthlyFee { get; set; }
        public int MaxUsers { get; set; }
        public int MaxBranches { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
    }
}