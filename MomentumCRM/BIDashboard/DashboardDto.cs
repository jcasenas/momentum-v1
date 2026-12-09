using System;
using System.Collections.Generic;

namespace MomentumCRM.Models
{
    // Matches the API's DashboardDto. Labels are enum names ("TikTok", "InEditing", "Active").
    public class DashboardDto
    {
        public int ActiveCustomers { get; set; }
        public int NewCustomersThisQuarter { get; set; }
        public int PendingApprovals { get; set; }
        public int PendingDueSoon { get; set; }
        public int OpenInteractions { get; set; }
        public int NeedResponse { get; set; }
        public int ContractsExpiring { get; set; }
        public List<WeekCountDto> OutputByWeek { get; set; }
        public int OutputTotal { get; set; }
        public List<LabelCountDto> Platforms { get; set; }
        public List<LabelCountDto> Pipeline { get; set; }
        public List<MonthAmountDto> Revenue { get; set; }
        public decimal RevenueTarget { get; set; }
        public decimal RevenueTotal { get; set; }
        public List<ExpiringContractDto> ExpiringContracts { get; set; }
        public List<LabelCountDto> CustomerStatuses { get; set; }
    }

    public class WeekCountDto
    {
        public DateTime WeekStart { get; set; }
        public int Count { get; set; }
    }

    public class LabelCountDto
    {
        public string Label { get; set; }
        public int Count { get; set; }
    }

    public class MonthAmountDto
    {
        public DateTime Month { get; set; }
        public decimal Amount { get; set; }
    }

    public class ExpiringContractDto
    {
        public string CustomerName { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int DaysLeft { get; set; }
    }
}