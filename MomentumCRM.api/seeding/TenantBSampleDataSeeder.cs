using Microsoft.EntityFrameworkCore;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.seeding
{
    // Startup job for Tenant B: looks the agency up in Master, opens its database and runs TenantBSeeder.
    // Switched on with Seed:TenantB in appsettings.json. Safe to leave on by mistake: it skips when Tenant B already has customers.
    public static class TenantBSampleDataSeeder
    {
        public static async Task SeedTenantBAsync(IServiceProvider services, ILogger logger)
        {
            using var scope = services.CreateScope();
            var master = scope.ServiceProvider.GetRequiredService<MasterCrmDbContext>();
            var factory = scope.ServiceProvider.GetRequiredService<TenantDbContextFactory>();

            var company = await master.Companies.FirstOrDefaultAsync(c => c.CompanyCode == "B");
            if (company == null)
            {
                logger.LogWarning("Tenant B seed skipped: no agency with code B in Master.");
                return;
            }

            var database = await master.CompanyDatabases.FirstOrDefaultAsync(d => d.CompanyId == company.CompanyId && d.IsActive);
            if (database == null)
            {
                logger.LogWarning("Tenant B seed skipped: the agency has no active database in Master.");
                return;
            }

            try
            {
                using var ctx = factory.Create(company.CompanyCode, database.ServerName, database.DatabaseName);
                logger.LogInformation("Tenant B: {Result}", TenantBSeeder.Run(ctx));
            }
            catch (InvalidOperationException ex)
            {
                // already seeded, or an employee role is missing: say so and let the app keep starting
                logger.LogWarning("Tenant B seed skipped: {Message}", ex.Message);
            }
        }
    }
}