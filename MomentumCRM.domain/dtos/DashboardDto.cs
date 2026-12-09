using System;
using System.Collections.Generic;

namespace MomentumCRM.domain.dtos
{
    // Everything the Dashboard page shows
    public class DashboardDto
    {
        public int ActiveCustomers { get; set; }

        public int NewCustomersThisQuarter { get; set; }

        public int PendingApprovals { get; set; }

        public int PendingDueSoon { get; set; }          // pending requests due within 7 days

        public int OpenInteractions { get; set; }

        public int NeedResponse { get; set; }            // interactions still Open (nobody is handling them)

        public int ContractsExpiring { get; set; }       // Active contracts ending within 30 days

        public List<WeekCountDto> OutputByWeek { get; set; } = new List<WeekCountDto>();

        public int OutputTotal { get; set; }

        public List<LabelCountDto> Platforms { get; set; } = new List<LabelCountDto>();

        public List<LabelCountDto> Pipeline { get; set; } = new List<LabelCountDto>();

        public List<MonthAmountDto> Revenue { get; set; } = new List<MonthAmountDto>();

        public decimal RevenueTarget { get; set; }       // what the Active retainers should bring in each month

        public decimal RevenueTotal { get; set; }

        public List<ExpiringContractDto> ExpiringContracts { get; set; } = new List<ExpiringContractDto>();

        public List<LabelCountDto> CustomerStatuses { get; set; } = new List<LabelCountDto>();
    }

    public class WeekCountDto
    {
        public DateTime WeekStart { get; set; }

        public int Count { get; set; }
    }

    public class LabelCountDto
    {
        public string Label { get; set; } = string.Empty;

        public int Count { get; set; }
    }

    public class MonthAmountDto
    {
        public DateTime Month { get; set; }

        public decimal Amount { get; set; }
    }

    public class ExpiringContractDto
    {
        public string CustomerName { get; set; } = string.Empty;

        public DateTime ExpiryDate { get; set; }

        public int DaysLeft { get; set; }
    }
}