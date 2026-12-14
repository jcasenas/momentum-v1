using System;
using System.Collections.Generic;
using System.Text;

namespace MomentumCRM.domain.entities
{
    public class CompanyDatabase
    {
        public int CompanyDatabaseId { get; set; }

        public int CompanyId { get; set; }

        public string ServerName { get; set; } = string.Empty;

        public string DatabaseName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // The agency's full connection string, encrypted by the API. null = use the settings file or the shared template.
        public string? ConnectionStringProtected { get; set; }

        public Company? Company { get; set; }

        // ---- Screen-only (ignored in MasterCrmDbContext, never saved) ----
        public string? AgencyCode { get; set; }

        public string? AgencyName { get; set; }

        public string? Source { get; set; }               // Settings file, Saved in Master, Shared template, Missing

        public string? ConnectionString { get; set; }     // only sent from the screen when the Super Admin replaces it. Never sent back.

        public bool IsConnected { get; set; }             // the result of a connection test

        public string? Message { get; set; }              // what the test said
    }
}