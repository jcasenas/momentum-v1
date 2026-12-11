using System;

namespace MomentumCRM.domain.dtos
{
    // Where an agency's database connection comes from. The connection string itself is never sent to the screen.
    public class ConnectionDto
    {
        public int CompanyId { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string ServerName { get; set; } = string.Empty;

        public string DatabaseName { get; set; } = string.Empty;

        public string Source { get; set; } = string.Empty;     // Settings file, Saved in Master, Shared template, Missing
    }

    public class ConnectionRequest
    {
        public string ConnectionString { get; set; } = string.Empty;
    }

    public class ConnectionTestDto
    {
        public bool Ok { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}