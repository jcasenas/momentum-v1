using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.seeding
{
    // Tenant B bulk sample data: 50 new customers, each with one retainer, one contract and one payment
    // (50 + 50 + 50 + 50 = 200 rows).
    //
    // There is NO "already has customers" check on purpose: every run adds another 50 customers.
    // Only the names are checked, so a run never reuses a name that is already in the Customers table.
    // Turn Seed:TenantBBulk back to false after the run that needed it.
    public static class TenantBBulkSeeder
    {
        private const int CustomerCount = 50;
        private const int ActiveCount = 42;     // customers 0..41 Active, 42..45 Paused, 46..49 Churned
        private const int PausedCount = 4;

        private static readonly string[] FirstNames =
        {
            "Alessandra", "Andrea", "Angelo", "Bianca", "Carmela", "Cedric", "Dominic", "Elaine", "Francis", "Gabriel",
            "Hannah", "Isaac", "Jasmine", "Kevin", "Lorraine", "Miguel", "Nicole", "Oscar", "Patricia", "Quincy",
            "Rhea", "Samuel", "Tessa", "Ulysses", "Vanessa", "Warren", "Xandra", "Yvette", "Zachary", "Aaron",
            "Bernadette", "Christian", "Diane", "Emmanuel", "Faith", "Gerald", "Isabel", "Jerome", "Katrina", "Leandro"
        };

        private static readonly string[] LastNames =
        {
            "Abad", "Aguilar", "Alvarez", "Bautista", "Castro", "Dizon", "Domingo", "Enriquez", "Flores", "Garcia",
            "Gonzales", "Herrera", "Ignacio", "Jimenez", "Lacson", "Magno", "Natividad", "Ocampo", "Pascual", "Quizon",
            "Ramos", "Salazar", "Tolentino", "Uy", "Valdez", "Yap", "Zamora", "Aquino", "Buenaventura", "Cruz",
            "Del Rosario", "Evangelista", "Fernandez", "Guevarra", "Hernandez", "Imperial", "Javier", "Lim", "Manalo", "Navarro"
        };

        // One row per customer to create
        private class Plan
        {
            public string Name = "";
            public ContentType Type;
            public CustomerStatus Status;
            public DateTime Start;
            public DateTime? End;               // Churned only
            public int ContractMonths;
            public RetainerTier Tier = null!;
            public Promotion? Promo;
        }

        // ---------- startup job (called from Program.cs when Seed:TenantBBulk is true) ----------
        public static async Task SeedAsync(IServiceProvider services, ILogger logger)
        {
            using var scope = services.CreateScope();
            var master = scope.ServiceProvider.GetRequiredService<MasterCrmDbContext>();
            var factory = scope.ServiceProvider.GetRequiredService<TenantDbContextFactory>();

            var company = await master.Companies.FirstOrDefaultAsync(c => c.CompanyCode == "B");
            if (company == null)
            {
                logger.LogWarning("Tenant B bulk seed skipped: no agency with code B in Master.");
                return;
            }

            var database = await master.CompanyDatabases.FirstOrDefaultAsync(d => d.CompanyId == company.CompanyId && d.IsActive);
            if (database == null)
            {
                logger.LogWarning("Tenant B bulk seed skipped: the agency has no active database in Master.");
                return;
            }

            try
            {
                using var ctx = factory.Create(company.CompanyCode, database.ServerName, database.DatabaseName);
                logger.LogInformation("Tenant B bulk seed: {Result}", Run(ctx));
            }
            catch (InvalidOperationException ex)
            {
                // a role, tier or the name pool is missing: say so and let the app keep starting
                logger.LogWarning("Tenant B bulk seed skipped: {Message}", ex.Message);
            }
        }

        // ---------- the seeder ----------
        public static string Run(TenantCrmDbContext ctx)
        {
            var admin = ActiveStaff(ctx, Role.Admin)[0];
            var managers = ActiveStaff(ctx, Role.Manager);

            var recorders = new List<Employee> { admin };
            recorders.AddRange(managers);

            var tiers = ctx.RetainerTiers
                .Where(t => t.IsActive && !t.IsArchived)
                .OrderBy(t => t.MonthlyFee)
                .ToList();
            if (tiers.Count == 0)
                throw new InvalidOperationException("Tenant B has no active retainer tier. Add one on the Tiers screen first.");

            var promos = ctx.Promotions.Where(p => p.IsActive).ToList();

            // Names already in the table are never reused
            var taken = new HashSet<string>(ctx.Customers.Select(c => c.Name), StringComparer.OrdinalIgnoreCase);

            var rnd = new Random();
            DateTime today = DateTime.UtcNow.Date;
            var contentTypes = Enum.GetValues<ContentType>();

            // ---------- plan the 50 customers ----------
            // Every customer gets exactly one retainer, contract and payment, so the dates are kept recent:
            // the one payment is for the month the retainer started, which leaves no earlier month unpaid.
            var plans = new List<Plan>();
            int attempts = 0;
            while (plans.Count < CustomerCount && attempts++ < 10000)
            {
                string name = FirstNames[rnd.Next(FirstNames.Length)] + " " + LastNames[rnd.Next(LastNames.Length)];
                if (!taken.Add(name)) continue;

                int i = plans.Count;
                var status = i < ActiveCount ? CustomerStatus.Active
                           : i < ActiveCount + PausedCount ? CustomerStatus.Paused
                           : CustomerStatus.Churned;

                DateTime start;
                DateTime? end = null;
                if (status == CustomerStatus.Active)
                    start = today.AddDays(-rnd.Next(0, 41));
                else if (status == CustomerStatus.Paused)
                    start = today.AddDays(-rnd.Next(60, 121));
                else
                {
                    start = today.AddDays(-rnd.Next(90, 181));
                    end = start.AddDays(rnd.Next(30, 61));
                }

                var tier = tiers[rnd.Next(tiers.Count)];
                var forMonth = new DateTime(start.Year, start.Month, 1);

                plans.Add(new Plan
                {
                    Name = name,
                    Type = contentTypes[rnd.Next(contentTypes.Length)],
                    Status = status,
                    Start = start,
                    End = end,
                    ContractMonths = rnd.Next(2) == 0 ? 6 : 12,
                    Tier = tier,
                    Promo = status == CustomerStatus.Active && rnd.NextDouble() < 0.25
                        ? PickPromotion(promos, tier, forMonth, rnd)
                        : null
                });
            }

            if (plans.Count < CustomerCount)
                throw new InvalidOperationException("Ran out of unused customer names. Add more names to the seeder.");

            // ---------- build the rows ----------
            var customers = new List<Customer>();
            var retainers = new List<Retainer>();
            var contracts = new List<Contract>();
            var payments = new List<Payment>();

            for (int i = 0; i < plans.Count; i++)
            {
                var p = plans[i];

                var customer = new Customer
                {
                    Name = p.Name,
                    Email = p.Name.Replace(" ", "").ToLower() + "@example.com",
                    MobileNumber = "+63 9" + rnd.Next(10, 100) + " " + rnd.Next(100, 1000) + " " + rnd.Next(1000, 10000),
                    ContentType = p.Type,
                    Status = p.Status,
                    ManagerId = Pick(managers, i).EmployeeId,
                    DateAdded = p.Start.AddDays(-7)
                };

                var contract = new Contract
                {
                    Customer = customer,
                    Version = 1,
                    SignedDate = p.Start,
                    ExpiryDate = p.Start.AddMonths(p.ContractMonths),
                    Status = p.Status == CustomerStatus.Churned ? ContractStatus.Terminated : ContractStatus.Active
                };

                var retainer = new Retainer
                {
                    Customer = customer,
                    RetainerTierId = p.Tier.RetainerTierId,
                    PromotionId = p.Promo?.PromotionId,
                    StartDate = p.Start,
                    EndDate = p.End,
                    Status = p.Status == CustomerStatus.Active ? RetainerStatus.Active
                           : p.Status == CustomerStatus.Paused ? RetainerStatus.Paused
                           : RetainerStatus.Cancelled
                };

                var forMonth = new DateTime(p.Start.Year, p.Start.Month, 1);
                DateTime paid = p.Start.AddDays(rnd.Next(0, 6));
                if (paid > today) paid = today;

                var payment = new Payment
                {
                    Retainer = retainer,
                    ForMonth = forMonth,
                    Amount = Due(p.Tier, p.Promo, forMonth),
                    PaidDate = paid,
                    RecordedById = Pick(recorders, i).EmployeeId,
                    Status = PaymentStatus.Paid
                };

                customers.Add(customer);
                contracts.Add(contract);
                retainers.Add(retainer);
                payments.Add(payment);
            }

            // ---------- save everything in one go ----------
            using var tx = ctx.Database.BeginTransaction();

            ctx.Customers.AddRange(customers);
            ctx.Contracts.AddRange(contracts);
            ctx.Retainers.AddRange(retainers);
            ctx.Payments.AddRange(payments);
            ctx.SaveChanges();

            tx.Commit();

            int total = customers.Count + contracts.Count + retainers.Count + payments.Count;
            return "Seeded " + customers.Count + " customers, " + retainers.Count + " retainers, "
                 + contracts.Count + " contracts and " + payments.Count + " payments (" + total + " rows).";
        }

        // Active employees of a role. Fails with a clear message when there is none.
        private static List<Employee> ActiveStaff(TenantCrmDbContext ctx, Role role)
        {
            var list = ctx.Employees
                .Where(e => e.IsActive && e.Role == role)
                .OrderBy(e => e.EmployeeId)
                .ToList();

            if (list.Count == 0)
                throw new InvalidOperationException("Tenant B has no active " + role + ". Add one on the Users screen first.");

            return list;
        }

        // Round robin, so the work is shared between the people of that role
        private static T Pick<T>(List<T> list, int i)
        {
            return list[i % list.Count];
        }

        // A random promotion that covers this tier and month, or null
        private static Promotion? PickPromotion(List<Promotion> promos, RetainerTier tier, DateTime month, Random rnd)
        {
            var usable = promos
                .Where(p => (p.RetainerTierId == null || p.RetainerTierId == tier.RetainerTierId)
                         && month >= p.StartDate && month <= p.EndDate)
                .ToList();

            return usable.Count == 0 ? null : usable[rnd.Next(usable.Count)];
        }

        // Tier fee minus the promotion, if the month falls inside it
        private static decimal Due(RetainerTier tier, Promotion? promo, DateTime month)
        {
            decimal fee = tier.MonthlyFee;
            if (promo != null && month >= promo.StartDate && month <= promo.EndDate)
                fee -= fee * promo.PercentOff / 100m;
            return Math.Round(fee, 2);
        }
    }
}