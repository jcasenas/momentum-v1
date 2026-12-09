using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.dtos;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.sync;

namespace MomentumCRM.api.services
{
    // Keeps the local databases (what the app uses) and the MonsterASP databases (the cloud copy) the same.
    // Settings (ConnectionStrings):
    //   LocalMaster, LocalTenantA, LocalTenantB, LocalTenantC = the LOCAL databases the app really uses
    //   MasterCrm, TenantA, TenantB, TenantC                  = the MonsterASP (cloud) databases
    // A tenant is synced when it has both. Nothing is synced while the cloud can't be reached.
    public class SyncService
    {
        // Rows both sides may have created on their own (seeded defaults) are matched by these columns
        private static readonly Dictionary<string, string[]> NaturalKeys = new Dictionary<string, string[]>
        {
            { "AspNetUsers", new[] { "NormalizedUserName" } },
            { "Companies", new[] { "CompanyCode" } },
            { "SubscriptionPlans", new[] { "Name" } },
            { "TermsVersions", new[] { "Version" } },
            { "RetainerTiers", new[] { "Name" } }
        };

        private readonly IServiceScopeFactory _scopes;
        private readonly TenantDbContextFactory _tenants;
        private readonly IConfiguration _config;
        private readonly ILogger<SyncService> _log;
        private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);
        private SyncStatusDto _last = new SyncStatusDto();

        public SyncService(IServiceScopeFactory scopes, TenantDbContextFactory tenants, IConfiguration config, ILogger<SyncService> log)
        {
            _scopes = scopes;
            _tenants = tenants;
            _config = config;
            _log = log;
        }

        private string? CloudMaster
        {
            get { return _config["ConnectionStrings:MasterCrm"]; }
        }

        public bool Configured
        {
            get { return !string.IsNullOrWhiteSpace(CloudMaster); }
        }

        // The tenant codes that have a cloud database in the settings: ConnectionStrings:TenantA -> "A"
        private List<string> TenantCodes()
        {
            return _config.GetSection("ConnectionStrings").GetChildren()
                .Select(c => c.Key)
                .Where(k => k.StartsWith("Tenant", StringComparison.OrdinalIgnoreCase) && k.Length > 6
                            && !k.Equals("TenantTemplate", StringComparison.OrdinalIgnoreCase))
                .Select(k => k.Substring(6))
                .ToList();
        }

        private static string Quick(string connection)
        {
            var builder = new SqlConnectionStringBuilder(connection) { ConnectTimeout = 8 };
            return builder.ConnectionString;
        }

        private MasterCrmDbContext CloudMasterContext()
        {
            var options = new DbContextOptionsBuilder<MasterCrmDbContext>().UseSqlServer(Quick(CloudMaster!)).Options;
            return new MasterCrmDbContext(options);
        }

        private TenantCrmDbContext CloudTenantContext(string code)
        {
            var options = new DbContextOptionsBuilder<TenantCrmDbContext>()
                .UseSqlServer(Quick(_config["ConnectionStrings:Tenant" + code]!)).Options;
            return new TenantCrmDbContext(options);
        }

        // What the screen shows: the last run plus how many local changes are waiting right now
        public SyncStatusDto GetStatus()
        {
            var status = new SyncStatusDto
            {
                Configured = Configured,
                Online = _last.Online,
                Running = _gate.CurrentCount == 0,
                Success = _last.Success,
                LastRunUtc = _last.LastRunUtc,
                Pushed = _last.Pushed,
                Pulled = _last.Pulled,
                Deleted = _last.Deleted,
                Message = _last.Message,
                Errors = _last.Errors
            };

            if (status.Configured) status.Pending = CountPending();
            return status;
        }

        private int CountPending()
        {
            int total = 0;
            try
            {
                using var scope = _scopes.CreateScope();
                total += SyncEngine.CountPending(scope.ServiceProvider.GetRequiredService<MasterCrmDbContext>());
            }
            catch { /* the local master may not be migrated yet */ }

            foreach (string code in TenantCodes())
            {
                try
                {
                    using var local = _tenants.Create(code, "", "");
                    total += SyncEngine.CountPending(local);
                }
                catch { /* that tenant is not migrated yet or not configured */ }
            }
            return total;
        }

        public async Task<SyncStatusDto> RunAsync()
        {
            if (!await _gate.WaitAsync(0))
            {
                var busy = GetStatus();
                busy.Message = "A sync is already running.";
                return busy;
            }

            try
            {
                _last = await Task.Run(RunCore);
            }
            finally
            {
                _gate.Release();
            }

            var status = GetStatus();
            return status;
        }

        private SyncStatusDto RunCore()
        {
            var status = new SyncStatusDto { Configured = Configured, LastRunUtc = DateTime.UtcNow };

            if (!Configured)
            {
                status.Message = "The cloud databases are not set up. Add the MonsterASP strings (MasterCrm, TenantA...) to ConnectionStrings in the API settings.";
                return status;
            }

            // Offline is normal for a local-first app: keep working locally and sync later
            try
            {
                using var probe = new SqlConnection(Quick(CloudMaster!));
                probe.Open();
            }
            catch (Exception ex)
            {
                _log.LogInformation("Sync skipped, the cloud is not reachable: {Message}", ex.Message);
                status.Online = false;
                status.Message = "Offline. Changes are saved on this computer and will sync when the cloud is reachable.";
                return status;
            }
            status.Online = true;

            var reports = new List<SyncReport>();

            try
            {
                using var scope = _scopes.CreateScope();
                var localMaster = scope.ServiceProvider.GetRequiredService<MasterCrmDbContext>();
                using var cloudMaster = CloudMasterContext();
                reports.Add(Step("Master", localMaster, cloudMaster));
            }
            catch (Exception ex)
            {
                reports.Add(Failed("Master", ex));
            }

            foreach (string code in TenantCodes())
            {
                try
                {
                    using var local = _tenants.Create(code, "", "");
                    using var cloud = CloudTenantContext(code);
                    reports.Add(Step("Tenant " + code, local, cloud));
                }
                catch (Exception ex)
                {
                    reports.Add(Failed("Tenant " + code, ex));
                }
            }

            status.Pushed = reports.Sum(r => r.Pushed);
            status.Pulled = reports.Sum(r => r.Pulled);
            status.Deleted = reports.Sum(r => r.Deleted);
            status.Errors = reports.SelectMany(r => r.Errors.Select(e => r.Name + " - " + e)).Distinct().Take(20).ToList();
            status.Success = status.Errors.Count == 0;
            status.Message = status.Success
                ? "Synced. Sent " + status.Pushed + ", received " + status.Pulled + ", deleted " + status.Deleted + "."
                : "Synced with problems. Rows that failed are tried again next time.";
            return status;
        }

        // Both sides get any new migration first, then the data is compared
        private SyncReport Step(string name, DbContext local, DbContext cloud)
        {
            local.Database.Migrate();
            cloud.Database.Migrate();
            var report = SyncEngine.Run(local, cloud, name, NaturalKeys);
            _log.LogInformation("Sync {Name}: sent {Pushed}, received {Pulled}, deleted {Deleted}, failed {Skipped}",
                name, report.Pushed, report.Pulled, report.Deleted, report.Skipped);
            return report;
        }

        private SyncReport Failed(string name, Exception ex)
        {
            _log.LogError(ex, "Sync of {Name} failed", name);
            var report = new SyncReport { Name = name };
            report.Errors.Add(ex.InnerException != null ? ex.InnerException.Message : ex.Message);
            return report;
        }
    }
}