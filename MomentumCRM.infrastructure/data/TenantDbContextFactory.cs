using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace MomentumCRM.infrastructure.data
{
    // Builds a context for one tenant's database. The connection comes from, in this order:
    //   1. ConnectionStrings:LocalTenant<company code> in the settings file (LocalTenantA, LocalTenantB...). These are the LOCAL
    //      databases. The MonsterASP ones (TenantA...) are only touched by the sync.
    //   2. a connection string the Super Admin saved for the agency in the Master database
    //   3. ConnectionStrings:TenantTemplate = one shared login, with the server and database name from Master
    // Use with: using var ctx = factory.Create(companyCode, serverName, databaseName);
    public class TenantDbContextFactory
    {
        private readonly IConfiguration _config;
        private readonly ITenantConnectionResolver? _stored;

        public TenantDbContextFactory(IConfiguration config, ITenantConnectionResolver? stored = null)
        {
            _config = config;
            _stored = stored;
        }

        public TenantCrmDbContext Create(string companyCode, string serverName, string databaseName)
        {
            return CreateFromConnection(BuildConnection(companyCode, serverName, databaseName));
        }

        // For a connection string that is not saved yet (testing it, or creating an agency)
        public TenantCrmDbContext CreateFromConnection(string connectionString)
        {
            var options = new DbContextOptionsBuilder<TenantCrmDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new TenantCrmDbContext(options);
        }

        private string BuildConnection(string companyCode, string serverName, string databaseName)
        {
            string? full = _config["ConnectionStrings:LocalTenant" + companyCode];
            if (!string.IsNullOrWhiteSpace(full))
                return full;

            string? stored = _stored?.GetStoredConnection(companyCode);
            if (!string.IsNullOrWhiteSpace(stored))
                return stored;

            string? template = _config["ConnectionStrings:TenantTemplate"];
            if (string.IsNullOrWhiteSpace(template))
                throw new InvalidOperationException(
                    "No connection for tenant " + companyCode + ". Save one for the agency in Settings, add ConnectionStrings:LocalTenant"
                    + companyCode + " to the settings file, or add ConnectionStrings:TenantTemplate.");

            var builder = new SqlConnectionStringBuilder(template)
            {
                DataSource = serverName,
                InitialCatalog = databaseName
            };
            return builder.ConnectionString;
        }
    }
}