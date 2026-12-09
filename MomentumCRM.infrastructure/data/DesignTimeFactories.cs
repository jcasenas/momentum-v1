using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace MomentumCRM.infrastructure.data
{
    // Only used by Add-Migration / Update-Database so the tools can build the contexts.
    // The app itself never uses these. Change the connection here if your SQL Server is not local.
    public class MasterDesignTimeFactory : IDesignTimeDbContextFactory<MasterCrmDbContext>
    {
        public MasterCrmDbContext CreateDbContext(string[] args)
        {
            string connection = Environment.GetEnvironmentVariable("MOMENTUM_MASTER_CONNECTION")
                ?? "Server=localhost;Database=MomentumMaster;Integrated Security=True;TrustServerCertificate=True";

            var options = new DbContextOptionsBuilder<MasterCrmDbContext>()
                .UseSqlServer(connection)
                .Options;

            return new MasterCrmDbContext(options);
        }
    }

    public class TenantDesignTimeFactory : IDesignTimeDbContextFactory<TenantCrmDbContext>
    {
        public TenantCrmDbContext CreateDbContext(string[] args)
        {
            string connection = Environment.GetEnvironmentVariable("MOMENTUM_TENANT_CONNECTION")
                ?? "Server=localhost;Database=MomentumTenantTemplate;Integrated Security=True;TrustServerCertificate=True";

            var options = new DbContextOptionsBuilder<TenantCrmDbContext>()
                .UseSqlServer(connection)
                .Options;

            return new TenantCrmDbContext(options);
        }
    }
}