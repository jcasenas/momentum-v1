using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.seeding
{
    // Runs at startup so a new migration (a new module's tables) reaches every tenant database by itself.
    // It also adds the default retainer tiers to a tenant that has none yet. Turn it off with MigrateOnStartup = false.
    public static class TenantMigrator
    {
        public static async Task MigrateAllAsync(IServiceProvider services, ILogger logger)
        {
            using var scope = services.CreateScope();
            var master = scope.ServiceProvider.GetRequiredService<MasterCrmDbContext>();
            var tenants = scope.ServiceProvider.GetRequiredService<TenantDbContextFactory>();

            await master.Database.MigrateAsync();
            await EnsureMasterDefaultsAsync(master);
            await DatabaseSeeder.EnsureSuperAdminAsync(scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>());

            // Archived plans are never handed to an agency
            var plans = await master.SubscriptionPlans.Where(p => !p.IsArchived).ToListAsync();
            var starter = plans.FirstOrDefault(p => p.MaxBranches == 0);
            var multiBranch = plans.FirstOrDefault(p => p.MaxBranches > 0);

            var databases = await master.CompanyDatabases
                .AsNoTracking()
                .Include(d => d.Company)
                .Where(d => d.IsActive)
                .ToListAsync();

            foreach (var d in databases)
            {
                if (d.Company == null) continue;

                // One unreachable tenant must not stop the others (or the API) from starting
                try
                {
                    using var ctx = tenants.Create(d.Company.CompanyCode, d.ServerName, d.DatabaseName);
                    await ctx.Database.MigrateAsync();

                    // An agency without a subscription gets one year on the plan that fits it (with branches or not)
                    if (!await master.CompanySubscriptions.AnyAsync(sub => sub.CompanyId == d.CompanyId))
                    {
                        var plan = await ctx.Branches.AnyAsync() ? multiBranch : starter;
                        if (plan != null)
                        {
                            master.CompanySubscriptions.Add(new CompanySubscription
                            {
                                CompanyId = d.CompanyId,
                                SubscriptionPlanId = plan.SubscriptionPlanId,
                                StartDate = DateTime.Today.AddMonths(-3),
                                EndDate = DateTime.Today.AddMonths(-3).AddYears(1),
                                Status = SubscriptionStatus.Active
                            });
                            await master.SaveChangesAsync();
                        }
                    }

                    if (!await ctx.RetainerTiers.AnyAsync())
                    {
                        ctx.RetainerTiers.AddRange(
                            new RetainerTier { Name = "Starter", MonthlyFee = 15000m, VideosPerMonth = 4 },
                            new RetainerTier { Name = "Growth", MonthlyFee = 30000m, VideosPerMonth = 8 },
                            new RetainerTier { Name = "Scale", MonthlyFee = 60000m, VideosPerMonth = 16 });
                        await ctx.SaveChangesAsync();
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Could not update tenant database {Database}", d.DatabaseName);
                }
            }
        }

        // The plans and the first version of the terms, added once
        private static async Task EnsureMasterDefaultsAsync(MasterCrmDbContext master)
        {
            if (!await master.SubscriptionPlans.AnyAsync())
            {
                master.SubscriptionPlans.AddRange(
                    new SubscriptionPlan { Name = "Starter", MonthlyFee = 1500m, MaxUsers = 10, MaxBranches = 0 },
                    new SubscriptionPlan { Name = "Multi-Branch", MonthlyFee = 4500m, MaxUsers = 30, MaxBranches = 5 });
                await master.SaveChangesAsync();
            }

            if (!await master.TermsVersions.AnyAsync())
            {
                master.TermsVersions.Add(new TermsVersion
                {
                    Version = 1,
                    Title = "Momentum Terms and Conditions",
                    Body =
                        "1. Using Momentum\r\n" +
                        "Momentum is a customer relationship tool for content agencies. You may use it only for your agency's work, " +
                        "and only with the permissions given to your role.\r\n\r\n" +
                        "2. Your account\r\n" +
                        "Keep your username and password private. You are responsible for what is done with your account. " +
                        "Tell your Admin at once if you think someone else has used it.\r\n\r\n" +
                        "3. Customer data\r\n" +
                        "Customer, contract, payment and feedback records are confidential. Do not copy them outside the system " +
                        "or share them with anyone who is not allowed to see them.\r\n\r\n" +
                        "4. Accuracy\r\n" +
                        "Record inquiries, complaints, feedback, requests and payments honestly and as they happen. " +
                        "Correct mistakes by voiding or editing, not by hiding them.\r\n\r\n" +
                        "5. Subscription\r\n" +
                        "Your agency's access depends on an active subscription. The plan sets how many users and branches the agency can have.\r\n\r\n" +
                        "6. Changes\r\n" +
                        "These terms may be updated. When they are, everyone is asked to accept the new version at their next login.\r\n\r\n" +
                        "7. Ending use\r\n" +
                        "Access can be removed for misuse of the system or when the subscription ends."
                });
                await master.SaveChangesAsync();
            }
        }
    }
}