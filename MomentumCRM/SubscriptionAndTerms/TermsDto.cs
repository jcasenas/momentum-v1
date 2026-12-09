using System;
using System.Collections.Generic;

namespace MomentumCRM.Models
{
    public class TermsDto
    {
        public int Version { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public DateTime PublishedAt { get; set; }
        public bool AcceptedByMe { get; set; }
    }

    public class TermsReportDto
    {
        public int Version { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public DateTime PublishedAt { get; set; }
        public List<TermsAcceptanceDto> People { get; set; }
    }

    public class TermsAcceptanceDto
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public int? AcceptedVersion { get; set; }
        public DateTime? AcceptedAt { get; set; }
    }
}