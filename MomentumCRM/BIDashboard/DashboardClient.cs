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
        private readonly ApiClient _api;

        public DashboardClient(ApiClient api)
        {
            _api = api;
        }

        private static string Problem<T>(ApiResponse<T> r)
        {
            return r.Success && r.Data != null ? null : (r.Error ?? "The dashboard could not be loaded.");
        }

        // weeks: how far back the output and platform charts go. branchId null = all branches.
        public async Task<DashboardResult> GetAsync(int weeks, int? branchId)
        {
            weeks = Math.Min(Math.Max(weeks, 2), 26);
            string b = branchId.HasValue ? "?branchId=" + branchId.Value : "";

            var customers = _api.GetAsync<List<Customer>>("api/dashboard/customers" + b);
            var requests = _api.GetAsync<List<ContentRequest>>("api/dashboard/requests" + b);
            var interactions = _api.GetAsync<List<CustomerInteraction>>("api/dashboard/interactions" + b);
            var contracts = _api.GetAsync<List<Contract>>("api/dashboard/contracts" + b);
            var deliverables = _api.GetAsync<List<Deliverable>>("api/dashboard/deliverables" + b);
            var payments = _api.GetAsync<List<Payment>>("api/dashboard/payments" + b);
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
                Data = Build(weeks, customers.Result.Data, requests.Result.Data, interactions.Result.Data, contracts.Result.Data,
                             deliverables.Result.Data, payments.Result.Data, retainers.Result.Data)
            };
        }

        private static DashboardView Build(int weeks, List<Customer> customers, List<ContentRequest> requests, List<CustomerInteraction> interactions,
                                           List<Contract> contracts, List<Deliverable> deliverables, List<Payment> payments, List<Retainer> retainers)
        {
            DateTime today = DateTime.Today;
            DateTime firstWeek = StartOfWeek(today).AddDays(-7 * (weeks - 1));
            DateTime firstMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-5);

            var v = new DashboardView
            {
                ActiveCustomers = customers.Count(c => c.Status == CustomerStatus.Active),
                NewCustomersThisQuarter = customers.Count(c => c.DateAdded >= today.AddDays(-90)),
                PendingApprovals = requests.Count,
                PendingDueSoon = requests.Count(r => r.DueDate.HasValue && r.DueDate.Value <= today.AddDays(7)),
                OpenInteractions = interactions.Count,
                NeedResponse = interactions.Count(i => i.Status == InteractionStatus.Open),
                ContractsExpiring = contracts.Count
            };

            // Deliverables created per week
            for (int i = 0; i < weeks; i++)
            {
                DateTime start = firstWeek.AddDays(7 * i);
                v.OutputByWeek.Add(new WeekCount
                {
                    WeekStart = start,
                    Count = deliverables.Count(d => d.CreatedAt.Date >= start && d.CreatedAt.Date < start.AddDays(7))
                });
            }
            v.OutputTotal = v.OutputByWeek.Sum(w => w.Count);

            // One count per platform a deliverable is posted on
            var recent = deliverables.Where(d => d.CreatedAt >= firstWeek).ToList();
            foreach (Platform p in Enum.GetValues(typeof(Platform)))
                v.Platforms.Add(new LabelCount { Label = p.ToString(), Count = recent.Sum(d => d.Platforms.Count(x => x.Platform == p)) });

            foreach (DeliverableStatus s in Enum.GetValues(typeof(DeliverableStatus)))
                v.Pipeline.Add(new LabelCount { Label = s.ToString(), Count = deliverables.Count(d => d.Status == s) });

            // Revenue for the last six months against what the Active retainers should bring in
            for (int i = 0; i < 6; i++)
            {
                DateTime month = firstMonth.AddMonths(i);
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