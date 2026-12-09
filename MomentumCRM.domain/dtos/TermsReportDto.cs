using System;
using System.Collections.Generic;

namespace MomentumCRM.domain.dtos
{
    // For the Admin: the latest terms and who in the agency has accepted them
    public class TermsReportDto
    {
        public int Version { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

        public DateTime PublishedAt { get; set; }

        public List<TermsAcceptanceDto> People { get; set; } = new List<TermsAcceptanceDto>();
    }

    public class TermsAcceptanceDto
    {
        public int EmployeeId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public int? AcceptedVersion { get; set; }     // the newest version they accepted, if any

        public DateTime? AcceptedAt { get; set; }
    }
}