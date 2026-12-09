using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.seeding
{
    // Optional: brings Tenant C's sample payments up to date so the lapse policy has a realistic starting point.
    // The first sample data has ONE payment per retainer, so the policy would see almost every customer as months overdue.
    // This adds the missing monthly payments for the last three months (and this month) of the Active sample retainers, then leaves
    // a few customers unpaid on purpose so there is something to approve:
    //   3 customers unpaid for last month    -> a "pause their work" request
    //   1 customer unpaid for two months     -> an "end their contract" request
    //   2 customers unpaid for this month    -> a reminder, once the 7 days have passed
    // It only ADDS Paid payments for months that have none, so running it twice adds nothing new. Run it after the
    // customer seeder (Seed:SampleData), before the first lapse check.
    public static class TenantCLapseDemoSeeder
    {
        private const string Marker = "@sample.momentum.test";

        public static async Task SeedTenantCLapseDemoAsync(IServiceProvider services, ILogger logger)
        {
            try
            {
                using var scope = services.CreateScope();
                var master = scope.ServiceProvider.GetRequiredService<MasterCrmDbContext>();
                var tenants = scope.ServiceProvider.GetRequiredService<TenantDbContextFactory>();

                var db = await master.CompanyDatabases
                    .AsNoTracking()
                    .Include(d => d.Company)
                    .FirstOrDefaultAsync(d => d.IsActive && d.Company != null && d.Company.CompanyCode == "C");
                if (db == null)
                {
                    logger.LogWarning("Lapse demo data: Tenant C was not found.");
                    return;
                }

                using var ctx = tenants.Create("C", db.ServerName, db.DatabaseName);

                var retainers = await ctx.Retainers
                    .Include(r => r.Customer)
                    .Include(r => r.Tier)
                    .Include(r => r.Promotion)
                    .Where(r => r.Status == RetainerStatus.Active && !r.IsArchived
                             && r.Customer != null && r.Customer.Email != null && r.Customer.Email.EndsWith(Marker))
                    .OrderBy(r => r.RetainerId)
                    .ToListAsync();
                if (retainers.Count < 8)
                {
                    logger.LogWarning("Lapse demo data: add the Tenant C sample customers first (Seed:SampleData).");
                    return;
                }

                var admin = await ctx.Employees.Where(e => e.Role == Role.Admin && e.IsActive).OrderBy(e => e.EmployeeId).FirstOrDefaultAsync();
                if (admin == null)
                {
                    logger.LogWarning("Lapse demo data: Tenant C needs an Admin.");
                    return;
                }

                DateTime today = DateTime.Today;
                var thisMonth = new DateTime(today.Year, today.Month, 1);
                var earliest = thisMonth.AddMonths(-3);

                // payments that already exist (not voided), per customer and month
                var have = (await ctx.Payments
                        .Where(p => p.Status != PaymentStatus.Voided && p.ForMonth >= earliest && p.Retainer != null)
                        .Select(p => new { p.Retainer!.CustomerId, p.ForMonth })
                        .ToListAsync())
                    .Select(x => (x.CustomerId, x.ForMonth))
                    .ToHashSet();

                // who stays unpaid on purpose (the same people every run): only customers with no payment already in those months
                var rnd = new Random(7);
                var ordered = retainers.OrderBy(_ => rnd.Next()).ToList();
                var taken = new HashSet<int>();
                Func<int, Func<Retainer, bool>, HashSet<int>> pick = (count, free) =>
                {
                    var chosen = ordered.Where(r => !taken.Contains(r.CustomerId) && free(r)).Take(count).Select(r => r.CustomerId).ToList();
                    foreach (int id in chosen) taken.Add(id);
                    return chosen.ToHashSet();
                };
                DateTime lastMonth = thisMonth.AddMonths(-1), twoAgo = thisMonth.AddMonths(-2);
                var unpaidTwoMonths = pick(1, r => r.StartDate.Date < lastMonth && !have.Contains((r.CustomerId, twoAgo)) && !have.Contains((r.CustomerId, lastMonth)) && !have.Contains((r.CustomerId, thisMonth)));
                var unpaidLastMonth = pick(3, r => r.StartDate.Date < thisMonth && !have.Contains((r.CustomerId, lastMonth)) && !have.Contains((r.CustomerId, thisMonth)));
                var unpaidThisMonth = pick(2, r => !have.Contains((r.CustomerId, thisMonth)));

                var managers = await ctx.Employees.Where(e => e.Role == Role.Manager && e.IsActive).ToListAsync();
                var payments = new List<Payment>();
                int n = 0;

                foreach (Retainer r in retainers)
                {
                    DateTime start = r.StartDate.Date;
                    DateTime startMonth = new DateTime(start.Year, start.Month, 1);

                    for (DateTime m = earliest; m <= thisMonth; m = m.AddMonths(1))
                    {
                        if (m < startMonth) continue;
                        if (r.EndDate.HasValue && m > r.EndDate.Value) continue;
                        if (have.Contains((r.CustomerId, m))) continue;

                        bool last = m == thisMonth.AddMonths(-1);
                        bool previous = m == thisMonth.AddMonths(-2);
                        bool current = m == thisMonth;
                        if (unpaidLastMonth.Contains(r.CustomerId) && (last || current)) continue;
                        if (unpaidTwoMonths.Contains(r.CustomerId) && (previous || last || current)) continue;
                        if (unpaidThisMonth.Contains(r.CustomerId) && current) continue;

                        // paid a few days into the month (never in the future, never before the retainer started)
                        DateTime paid = m.AddDays(2 + (n++ % 14));
                        if (paid < start) paid = start;
                        if (paid > today) paid = today;
                        if (current && paid < m) continue;

                        decimal fee = r.Tier?.MonthlyFee ?? 0;
                        decimal percent = r.Promotion?.PercentOff ?? 0;
                        if (fee <= 0) continue;

                        Employee? manager = managers.FirstOrDefault(e => e.BranchId == r.Customer!.BranchId);
                        payments.Add(new Payment
                        {
                            RetainerId = r.RetainerId,
                            ForMonth = m,
                            Amount = Math.Round(fee * (1 - percent / 100m), 2),
                            PaidDate = paid,
                            RecordedById = (n % 2 == 0 && manager != null) ? manager.EmployeeId : admin.EmployeeId,
                            Status = PaymentStatus.Paid
                        });
                    }
                }

                if (payments.Count == 0)
                {
                    logger.LogInformation("Lapse demo data: nothing to add.");
                    return;
                }

                ctx.Payments.AddRange(payments);
                await ctx.SaveChangesAsync();
                logger.LogInformation("Lapse demo data added to Tenant C: {Count} payments.", payments.Count);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Lapse demo data for Tenant C failed. Nothing was added.");
            }
        }
    }
}
