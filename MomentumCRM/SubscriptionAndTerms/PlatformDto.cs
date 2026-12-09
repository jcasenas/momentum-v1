using System;

namespace MomentumCRM.Models
{
    public class TermsVersionDto
    {
        public int Version { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public DateTime PublishedAt { get; set; }
        public int AcceptedCount { get; set; }
    }

    // Source is text: "Settings file", "Saved in Master", "Shared template", "Missing"
    public class ConnectionDto
    {
        public int CompanyId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string ServerName { get; set; }
        public string DatabaseName { get; set; }
        public string Source { get; set; }
    }

    public class ConnectionTestDto
    {
        public bool Ok { get; set; }
        public string Message { get; set; }
    }
}