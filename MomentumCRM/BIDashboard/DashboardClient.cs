using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class DashboardResult
    {
        public bool Success { get; set; }
        public string Error { get; set; }
        public DashboardView Data { get; set; }
    }

    // Asks the API for the plain lists behind the Dashboard and works the numbers out here
    public class DashboardClient
    {
        public const int MaxDays = 182;   // about 6 months

        private readonly ApiClient _api;

        public DashboardClient(ApiClient api)
        {
            _api = api;
        }

        private static string Problem<T>(ApiResponse<T> r)
        {
            return r.Success && r.Data != null ? null : (r.Error ?? "The dashboard could not be loaded.");
        }

        // The time-based charts (output, revenue, new customers) cover from..to; the rest shows how things stand now.
        // branchId null = all branches. The range is held to 6 months.
        public async Task<DashboardResult> GetAsync(DateTime from, DateTime to, int? branchId)
        {
            from = from.Date;
            to = to.Date;
            if (to < from) to = from;
            if ((to - from).TotalDays > MaxDays) from = to.AddDays(-MaxDays);

            string b = branchId.HasValue ? "?branchId=" + branchId.Value : "";
            string paymentsUrl = "api/dashboard/payments?from=" + from.ToString("yyyy-MM-dd") + (branchId.HasValue ? "&branchId=" + branchId.Value : "");

            var customers = _api.GetAsync<List<Customer>>("api/dashboard/customers" + b);
            var requests = _api.GetAsync<List<ContentRequest>>("api/dashboard/requests" + b);
            var interactions = _api.GetAsync<List<CustomerInteraction>>("api/dashboard/interactions" + b);
            var contracts = _api.GetAsync<List<Contract>>("api/dashboard/contracts" + b);
            var deliverables = _api.GetAsync<List<Deliverable>>("api/dashboard/deliverables" + b);
            var payments = _api.GetAsync<List<Payment>>(paymentsUrl);
            var retainers = _api.GetAsync<List<Retainer>>("api/dashboard/retainers" + b);
            await Task.WhenAll(new Task[] { customers, requests, interactions, contracts, deliverables, payments, retainers });

            string error = new[]
            {
                Problem(customers.Result), Problem(requests.Result), Problem(interactions.Result), Problem(contracts.Result),
                Problem(deliverables.Result), Problem(payments.Result), Problem(retainers.Result)
            }.FirstOrDefault(e => e != null);
            if (error != null) return new DashboardResult { Success = false, Error = error };

            return new DashboardResult
            {
                Success = true,
                Data = Build(from, to, customers.Result.Data, requests.Result.Data, interactions.Result.Data, contracts.Result.Data,
                             deliverables.Result.Data, payments.Result.Data, retainers.Result.Data)
            };
        }

        private static DashboardView Build(DateTime from, DateTime to, List<Customer> customers, List<ContentRequest> requests, List<CustomerInteraction> interactions,
                                           List<Contract> contracts, List<Deliverable> deliverables, List<Payment> payments, List<Retainer> retainers)
        {
            DateTime today = DateTime.Today;

            var v = new DashboardView
            {
                ActiveCustomers = customers.Count(c => c.Status == CustomerStatus.Active),
                NewCustomers = customers.Count(c => c.DateAdded >= from && c.DateAdded < to.AddDays(1)),
                RangeFrom = from,
                RangeTo = to,
                PendingApprovals = requests.Count,
                PendingDueSoon = requests.Count(r => r.DueDate.HasValue && r.DueDate.Value <= today.AddDays(7)),
                OpenInteractions = interactions.Count,
                NeedResponse = interactions.Count(i => i.Status == InteractionStatus.Open),
                ContractsExpiring = contracts.Count
            };

            // Deliverables created per week. The first and last week only count the days inside the range.
            for (DateTime start = StartOfWeek(from); start <= to; start = start.AddDays(7))
            {
                DateTime lo = start < from ? from : start;
                DateTime hi = start.AddDays(7) > to.AddDays(1) ? to.AddDays(1) : start.AddDays(7);
                v.OutputByWeek.Add(new WeekCount
                {
                    WeekStart = start,
                    Count = deliverables.Count(d => d.CreatedAt.Date >= lo && d.CreatedAt.Date < hi)
                });
            }
            v.OutputTotal = v.OutputByWeek.Sum(w => w.Count);

            // One count per platform a deliverable is posted on
            var recent = deliverables.Where(d => d.CreatedAt.Date >= from && d.CreatedAt.Date <= to).ToList();
            foreach (Platform p in Enum.GetValues(typeof(Platform)))
                v.Platforms.Add(new LabelCount { Label = p.ToString(), Count = recent.Sum(d => d.Platforms.Count(x => x.Platform == p)) });

            foreach (DeliverableStatus s in Enum.GetValues(typeof(DeliverableStatus)))
                v.Pipeline.Add(new LabelCount { Label = s.ToString(), Count = deliverables.Count(d => d.Status == s) });

            // Revenue for each month the range touches, against what the Active retainers should bring in
            DateTime firstMonth = new DateTime(from.Year, from.Month, 1);
            DateTime lastMonth = new DateTime(to.Year, to.Month, 1);
            for (DateTime month = firstMonth; month <= lastMonth; month = month.AddMonths(1))
            {
                v.Revenue.Add(new MonthAmount
                {
                    Month = month,
                    Amount = payments.Where(p => p.ForMonth.Year == month.Year && p.ForMonth.Month == month.Month).Sum(p => p.Amount)
                });
            }
            v.RevenueTotal = v.Revenue.Sum(r => r.Amount);
            v.RevenueTarget = retainers.Sum(r => Math.Round(Convert.ToDecimal(r.MonthlyFee) * (1 - Convert.ToDecimal(r.PercentOff) / 100m), 2));

            v.ExpiringAll = contracts.OrderBy(c => c.ExpiryDate).Select(c => new ExpiringContract
            {
                CustomerId = c.CustomerId,
                CustomerName = c.CustomerName ?? "",
                ExpiryDate = c.ExpiryDate,
                DaysLeft = (c.ExpiryDate.Date - today).Days
            }).ToList();
            v.ExpiringContracts = v.ExpiringAll.Take(5).ToList();

            foreach (CustomerStatus s in Enum.GetValues(typeof(CustomerStatus)))
                v.CustomerStatuses.Add(new LabelCount { Label = s.ToString(), Count = customers.Count(c => c.Status == s) });

            // the records behind the number cards (the detail window previews them)
            v.Customers = customers;
            v.Requests = requests;
            v.Interactions = interactions;
            v.Contracts = contracts;

            // for Open Retention
            v.ActiveRetainers = retainers;
            v.PaidPayments = payments;
            v.PausedCustomers = new HashSet<int>(customers.Where(c => c.Status == CustomerStatus.Paused).Select(c => c.CustomerId));
            v.ComplaintsByCustomer = interactions
                .Where(i => i.Type.ToString() == "Feedback" && i.Sentiment.ToString() == "Negative" && i.Status != InteractionStatus.Resolved)
                .GroupBy(i => i.CustomerId)
                .ToDictionary(g => g.Key, g => g.Count());

            return v;
        }

        // Monday of the week a date is in
        private static DateTime StartOfWeek(DateTime date)
        {
            int back = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-back);
        }
    }
}