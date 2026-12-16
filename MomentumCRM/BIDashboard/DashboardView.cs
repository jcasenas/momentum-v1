using System;
using System.Collections.Generic;
using MomentumCRM.domain.entities;

namespace MomentumCRM.Models
{
    // What the Dashboard shows, worked out on the screen from the entity lists the API returns.
    // It is never sent anywhere. Labels are enum names ("TikTok", "InEditing", "Active").
    public class DashboardView
    {
        public int ActiveCustomers { get; set; }
        public int NewCustomers { get; set; }                                  // added within the chosen range
        public DateTime RangeFrom { get; set; }                                // the range the page was built for
        public DateTime RangeTo { get; set; }
        public int PendingApprovals { get; set; }
        public int PendingDueSoon { get; set; }
        public int OpenInteractions { get; set; }
        public int NeedResponse { get; set; }
        public int ContractsExpiring { get; set; }
        public List<WeekCount> OutputByWeek { get; set; } = new List<WeekCount>();
        public int OutputTotal { get; set; }
        public List<LabelCount> Platforms { get; set; } = new List<LabelCount>();
        public List<LabelCount> Pipeline { get; set; } = new List<LabelCount>();
        public List<MonthAmount> Revenue { get; set; } = new List<MonthAmount>();
        public decimal RevenueTarget { get; set; }
        public decimal RevenueTotal { get; set; }
        public List<ExpiringContract> ExpiringContracts { get; set; } = new List<ExpiringContract>();   // the first five
        public List<ExpiringContract> ExpiringAll { get; set; } = new List<ExpiringContract>();         // every one within 30 days
        public List<LabelCount> CustomerStatuses { get; set; } = new List<LabelCount>();

        // The records behind the four number cards (the detail window previews them)
        public List<Customer> Customers { get; set; } = new List<Customer>();
        public List<ContentRequest> Requests { get; set; } = new List<ContentRequest>();               // waiting for approval
        public List<CustomerInteraction> Interactions { get; set; } = new List<CustomerInteraction>(); // not resolved yet
        public List<Contract> Contracts { get; set; } = new List<Contract>();                          // ending within 30 days

        // What Open Retention needs to say why a customer is at risk
        public List<Retainer> ActiveRetainers { get; set; } = new List<Retainer>();
        public List<Payment> PaidPayments { get; set; } = new List<Payment>();
        public HashSet<int> PausedCustomers { get; set; } = new HashSet<int>();
        public Dictionary<int, int> ComplaintsByCustomer { get; set; } = new Dictionary<int, int>();   // unresolved complaints
    }

    public class WeekCount
    {
        public DateTime WeekStart { get; set; }
        public int Count { get; set; }
    }

    public class LabelCount
    {
        public string Label { get; set; }
        public int Count { get; set; }
    }

    public class MonthAmount
    {
        public DateTime Month { get; set; }
        public decimal Amount { get; set; }
    }

    public class ExpiringContract
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int DaysLeft { get; set; }
    }
}