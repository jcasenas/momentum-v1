using Microsoft.EntityFrameworkCore;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.services
{
    // Looks for late payments in every agency a minute after the API starts and then every few hours.
    // It raises notices for the Admin and emails the customers' payment reminders (7 days overdue, and once more a week later).
    // It never pauses or ends anything: the Admin approves that, and the customer is emailed then.
    // Turn it off with Lapse:CheckEnabled = false.
    public class LapseBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly IConfiguration _config;
        private readonly ILogger<LapseBackgroundService> _logger;

        public LapseBackgroundService(IServiceProvider services, IConfiguration config, ILogger<LapseBackgroundService> logger)
        {
            _services = services;
            _config = config;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_config.GetValue<bool>("Lapse:CheckEnabled", true)) return;

            try { await Task.Delay(TimeSpan.FromSeconds(60), stoppingToken); }
            catch (OperationCanceledException) { return; }

            while (!stoppingToken.IsCancellationRequested)
            {
                await RunOnceAsync();

                try { await Task.Delay(TimeSpan.FromHours(_config.GetValue<int>("Lapse:CheckEveryHours", 6)), stoppingToken); }
                catch (OperationCanceledException) { break; }
            }
        }

        private async Task RunOnceAsync()
        {
            try
            {
                using var scope = _services.CreateScope();
                var master = scope.ServiceProvider.GetRequiredService<MasterCrmDbContext>();
                var tenants = scope.ServiceProvider.GetRequiredService<TenantDbContextFactory>();
                var email = new BrevoEmailSender(_config);

                var databases = await master.CompanyDatabases.AsNoTracking().Include(d => d.Company).Where(d => d.IsActive).ToListAsync();
                foreach (var d in databases)
                {
                    if (d.Company == null) continue;

                    // One agency that can't be reached must not stop the others
                    try
                    {
                        using var ctx = tenants.Create(d.Company.CompanyCode, d.ServerName, d.DatabaseName);
                        int created = new LapseService(ctx).Check();
                        if (created > 0) _logger.LogInformation("Lapse check for {Company}: {Count} new notices.", d.Company.CompanyCode, created);

                        int emailed = await new PaymentReminderService(ctx, email).RunAutoAsync(d.Company.CompanyName);
                        if (emailed > 0) _logger.LogInformation("Payment reminders for {Company}: {Count} emailed.", d.Company.CompanyCode, emailed);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Lapse check skipped for {Database}", d.DatabaseName);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lapse check failed.");
            }
        }
    }
}