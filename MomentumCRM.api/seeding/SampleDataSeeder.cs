using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.seeding
{
    // Optional sample data for Tenant A only: 50 customers, 50 contracts, 50 retainers and 50 payments (200 records).
    // Turn it on with Seed:SampleData = true. It only ADDS rows and never touches existing records:
    //  - every sample customer has an email ending in @sample.momentum.test, and if any exist it does nothing (safe to run twice)
    //  - names that already exist in the tenant are skipped
    //  - existing managers and tiers are reused; no employees are created
    // The tenant database must already have the latest migrations (MigrateOnStartup runs first in Program.cs).
    public static class SampleDataSeeder
    {
        private const string Marker = "@sample.momentum.test";
        private const int Count = 50;

        private static readonly string[] FirstNames =
        {
            "Maria", "Rafael", "Angelica", "Miguel", "Bianca", "Diego", "Patricia", "Emilio", "Carla", "Nathan"
        };

        private static readonly string[] LastNames =
        {
            "Aquino", "Bautista", "Castillo", "Navarro", "Mercado", "Soriano", "Villar", "Ramos", "Domingo", "Escobar"
        };

        private static readonly string[] Notes =
        {
            "Posts short-form videos three times a week. Wants a consistent look across reels.",
            "Growing fast on social media. Interested in monthly content planning.",
            "Prefers evening calls. Sends raw footage through a shared drive.",
            "Brand deals are a big part of the income. Needs quick turnaround on edits.",
            "Focus is on tutorials and product reviews. Likes clear captions on every video.",
            "Recently rebranded. Waiting on the new logo before the next shoot."
        };

        public static async Task SeedTenantAAsync(IServiceProvider services, ILogger logger)
        {
            try
            {
                using var scope = services.CreateScope();
                var master = scope.ServiceProvider.GetRequiredService<MasterCrmDbContext>();
                var tenants = scope.ServiceProvider.GetRequiredService<TenantDbContextFactory>();

                var db = await master.CompanyDatabases
                    .AsNoTracking()
                    .Include(d => d.Company)
                    .FirstOrDefaultAsync(d => d.IsActive && d.Company != null && d.Company.CompanyCode == "A");
                if (db == null)
                {
                    logger.LogWarning("Sample data: Tenant A was not found.");
                    return;
                }

                using var ctx = tenants.Create("A", db.ServerName, db.DatabaseName);

                if (await ctx.Customers.AnyAsync(c => c.Email != null && c.Email.EndsWith(Marker)))
                {
                    logger.LogInformation("Sample data: already added to Tenant A, skipping.");
                    return;
                }

                var managers = await ctx.Employees
                    .Where(e => e.Role == Role.Manager && e.IsActive)
                    .OrderBy(e => e.EmployeeId)
                    .ToListAsync();
                var recorder = await ctx.Employees.Where(e => e.Role == Role.Admin && e.IsActive).FirstOrDefaultAsync()
                               ?? managers.FirstOrDefault();
                var tiers = await ctx.RetainerTiers.Where(t => t.IsActive).OrderBy(t => t.MonthlyFee).ToListAsync();

                if (managers.Count == 0 || recorder == null || tiers.Count == 0)
                {
                    logger.LogWarning("Sample data: Tenant A needs at least one active manager and one active retainer tier.");
                    return;
                }

                var rnd = new Random(2026);
                DateTime today = DateTime.Today;
                var thisMonth = new DateTime(today.Year, today.Month, 1);

                await using var tx = await ctx.Database.BeginTransactionAsync();

                // ---------- promotions (not counted in the 200) ----------
                if (!await ctx.Promotions.AnyAsync(p => p.Name.StartsWith("Sample:")))
                {
                    ctx.Promotions.AddRange(
                        new Promotion { Name = "Sample: Early Bird 10%", PercentOff = 10m, StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 6, 30), IsActive = true },
                        new Promotion { Name = "Sample: Loyalty 15%", PercentOff = 15m, StartDate = new DateTime(2026, 7, 1), EndDate = new DateTime(2026, 12, 31), IsActive = true });
                    await ctx.SaveChangesAsync();
                }
                var promotions = await ctx.Promotions.Where(p => p.Name.StartsWith("Sample:")).ToListAsync();

                // ---------- names that are not already used ----------
                var taken = (await ctx.Customers.Select(c => c.Name).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var names = FirstNames
                    .SelectMany(f => LastNames.Select(l => f + " " + l))
                    .Where(n => !taken.Contains(n))
                    .OrderBy(_ => rnd.Next())
                    .Take(Count)
                    .ToList();
                if (names.Count < Count)
                {
                    logger.LogWarning("Sample data: not enough unused names.");
                    return;
                }

                // ---------- 50 customers (all Active) ----------
                var contentTypes = Enum.GetValues<ContentType>();
                var signedDates = new List<DateTime>();
                var customers = new List<Customer>();
                for (int i = 0; i < Count; i++)
                {
                    // Every 12th contract is about to expire (5 to 21 days left), so the dashboard has something to flag
                    DateTime signed = i % 12 == 0
                        ? today.AddYears(-1).AddDays(5 + i / 3)
                        : new DateTime(2026, 1, 5).AddDays(rnd.Next(0, 268));
                    signedDates.Add(signed);

                    string email = names[i].ToLower().Replace(' ', '.') + Marker;
                    customers.Add(new Customer
                    {
                        BranchId = null,
                        ManagerId = managers[i % managers.Count].EmployeeId,
                        Name = names[i],
                        Email = email,
                        MobileNumber = "+63 9" + rnd.Next(10, 100) + " " + rnd.Next(100, 1000) + " " + rnd.Next(1000, 10000),
                        InternalNotes = Notes[i % Notes.Length],
                        ContentType = contentTypes[i % contentTypes.Length],
                        Status = CustomerStatus.Active,
                        DateAdded = signed.AddDays(-rnd.Next(7, 30))
                    });
                }
                ctx.Customers.AddRange(customers);
                await ctx.SaveChangesAsync();

                // ---------- 50 contracts (one Active contract per customer) ----------
                var contracts = new List<Contract>();
                for (int i = 0; i < Count; i++)
                {
                    DateTime signed = signedDates[i];
                    contracts.Add(new Contract
                    {
                        CustomerId = customers[i].CustomerId,
                        Version = 1,
                        SignedDate = signed,
                        ExpiryDate = signed.AddYears(i % 12 == 0 ? 1 : (i % 3 == 0 ? 2 : 1)),
                        Status = ContractStatus.Active
                    });
                }
                ctx.Contracts.AddRange(contracts);

                // ---------- 50 retainers (one per customer, ending on or before the contract expiry) ----------
                var retainers = new List<Retainer>();
                for (int i = 0; i < Count; i++)
                {
                    DateTime start = signedDates[i];
                    RetainerStatus status = i % 11 == 5 ? RetainerStatus.Paused
                                          : i % 17 == 3 ? RetainerStatus.Cancelled
                                          : RetainerStatus.Active;
                    DateTime end = status == RetainerStatus.Cancelled ? start.AddMonths(6) : contracts[i].ExpiryDate;

                    Promotion? promo = null;
                    if (i % 4 == 1 && status != RetainerStatus.Cancelled)
                        promo = promotions.FirstOrDefault(p => p.StartDate <= start && start <= p.EndDate);

                    retainers.Add(new Retainer
                    {
                        CustomerId = customers[i].CustomerId,
                        RetainerTierId = tiers[i % tiers.Count].RetainerTierId,
                        PromotionId = promo?.PromotionId,
                        StartDate = start,
                        EndDate = end,
                        Status = status
                    });
                }
                ctx.Retainers.AddRange(retainers);
                await ctx.SaveChangesAsync();

                // ---------- 50 payments, only on Active retainers ----------
                // First 20 Active retainers: last month and this month. Next 10: last month only. The rest stay Pending for this month.
                // Two of the payments are Voided (a mistake that was corrected), so they don't count towards the month.
                var tierFee = tiers.ToDictionary(t => t.RetainerTierId, t => t.MonthlyFee);
                var promoPercent = promotions.ToDictionary(p => p.PromotionId, p => p.PercentOff);
                var payments = new List<Payment>();
                var active = retainers.Where(r => r.Status == RetainerStatus.Active).ToList();

                for (int k = 0; k < active.Count && payments.Count < Count; k++)
                {
                    var r = active[k];
                    var months = new List<DateTime> { thisMonth.AddMonths(-1) };
                    if (k < 20) months.Add(thisMonth);

                    decimal pct = r.PromotionId.HasValue && promoPercent.ContainsKey(r.PromotionId.Value) ? promoPercent[r.PromotionId.Value] : 0m;
                    decimal amount = Math.Round(tierFee[r.RetainerTierId] * (1 - pct / 100m), 2);

                    foreach (var month in months)
                    {
                        if (payments.Count >= Count) break;

                        int maxDay = month == thisMonth ? today.Day : 27;
                        bool voided = payments.Count == 7 || payments.Count == 33;
                        payments.Add(new Payment
                        {
                            RetainerId = r.RetainerId,
                            ForMonth = month,
                            Amount = amount,
                            PaidDate = new DateTime(month.Year, month.Month, rnd.Next(1, maxDay + 1)),
                            RecordedById = recorder.EmployeeId,
                            Status = voided ? PaymentStatus.Voided : PaymentStatus.Paid
                        });
                    }
                }
                ctx.Payments.AddRange(payments);
                await ctx.SaveChangesAsync();

                await tx.CommitAsync();
                logger.LogInformation("Sample data added to Tenant A: {Customers} customers, {Contracts} contracts, {Retainers} retainers, {Payments} payments.",
                    customers.Count, contracts.Count, retainers.Count, payments.Count);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Sample data for Tenant A failed. Nothing was added.");
            }
        }
    }
}