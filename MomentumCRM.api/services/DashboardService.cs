using MomentumCRM.domain.dtos;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.services
{
    // Works out the Dashboard for the logged-in user. Admin can look at one branch or all; a Manager sees their own branch.
    public class DashboardService
    {
        private readonly UserSession _session;
        private readonly DashboardRepository _repo;

        public DashboardService(TenantCrmDbContext ctx, UserSession session)
        {
            _session = session;
            _repo = new DashboardRepository(ctx);
        }

        public DashboardDto Build(int weeks, int? requestedBranchId)
        {
            int? branch = _session.Role == Role.Admin ? requestedBranchId : _session.BranchId;
            weeks = Math.Min(Math.Max(weeks, 2), 26);

            DateTime today = DateTime.Today;
            DateTime firstWeek = StartOfWeek(today).AddDays(-7 * (weeks - 1));
            var thisMonth = new DateTime(today.Year, today.Month, 1);
            DateTime firstMonth = thisMonth.AddMonths(-5);

            var dto = new DashboardDto
            {
                ActiveCustomers = _repo.ActiveCustomers(branch),
                NewCustomersThisQuarter = _repo.NewCustomers(today.AddDays(-90), branch),
                PendingApprovals = _repo.PendingRequests(branch, null),
                PendingDueSoon = _repo.PendingRequests(branch, today.AddDays(7)),
                OpenInteractions = _repo.OpenInteractions(branch, false),
                NeedResponse = _repo.OpenInteractions(branch, true),
                ContractsExpiring = _repo.ContractsExpiring(today, today.AddDays(30), branch)
            };

            // Deliverables created per week
            var created = _repo.DeliverableDates(firstWeek, branch);
            for (int i = 0; i < weeks; i++)
            {
                DateTime start = firstWeek.AddDays(7 * i);
                dto.OutputByWeek.Add(new WeekCountDto
                {
                    WeekStart = start,
                    Count = created.Count(c => c.Date >= start && c.Date < start.AddDays(7))
                });
            }
            dto.OutputTotal = dto.OutputByWeek.Sum(w => w.Count);

            var platforms = _repo.PlatformCounts(firstWeek, branch);
            foreach (Platform p in Enum.GetValues<Platform>())
                dto.Platforms.Add(new LabelCountDto { Label = p.ToString(), Count = platforms.TryGetValue(p, out var n) ? n : 0 });

            var pipeline = _repo.PipelineCounts(branch);
            foreach (DeliverableStatus s in Enum.GetValues<DeliverableStatus>())
                dto.Pipeline.Add(new LabelCountDto { Label = s.ToString(), Count = pipeline.TryGetValue(s, out var n) ? n : 0 });

            // Revenue for the last six months against what the Active retainers should bring in
            var paid = _repo.PaidByMonth(firstMonth, branch);
            for (int i = 0; i < 6; i++)
            {
                DateTime month = firstMonth.AddMonths(i);
                dto.Revenue.Add(new MonthAmountDto { Month = month, Amount = paid.TryGetValue(month, out var amount) ? amount : 0 });
            }
            dto.RevenueTotal = dto.Revenue.Sum(r => r.Amount);
            dto.RevenueTarget = _repo.ActiveRetainers(branch)
                .Sum(r => Math.Round((r.Tier?.MonthlyFee ?? 0) * (1 - (r.Promotion?.PercentOff ?? 0) / 100m), 2));

            dto.ExpiringContracts = _repo.ExpiringContracts(today, today.AddDays(30), branch, 5)
                .Select(c => new ExpiringContractDto
                {
                    CustomerName = c.Customer?.Name ?? "",
                    ExpiryDate = c.ExpiryDate,
                    DaysLeft = (c.ExpiryDate.Date - today).Days
                }).ToList();

            var statuses = _repo.CustomerStatusCounts(branch);
            foreach (CustomerStatus s in Enum.GetValues<CustomerStatus>())
                dto.CustomerStatuses.Add(new LabelCountDto { Label = s.ToString(), Count = statuses.TryGetValue(s, out var n) ? n : 0 });

            return dto;
        }

        // Monday of the week a date is in
        private static DateTime StartOfWeek(DateTime date)
        {
            int back = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-back);
        }
    }
}