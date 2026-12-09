namespace MomentumCRM.api.services
{
    // Runs the sync every few minutes while the API is up. Turn it off with Sync:Auto = false.
    public class SyncBackgroundService : BackgroundService
    {
        private readonly SyncService _sync;
        private readonly IConfiguration _config;
        private readonly ILogger<SyncBackgroundService> _log;

        public SyncBackgroundService(SyncService sync, IConfiguration config, ILogger<SyncBackgroundService> log)
        {
            _sync = sync;
            _config = config;
            _log = log;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_config.GetValue("Sync:Auto", true)) return;

            // let the API finish starting (and migrating) first
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await _sync.RunAsync();
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "Automatic sync failed");
                }

                int minutes = Math.Max(1, _config.GetValue("Sync:IntervalMinutes", 5));
                await Task.Delay(TimeSpan.FromMinutes(minutes), stoppingToken);
            }
        }
    }
}