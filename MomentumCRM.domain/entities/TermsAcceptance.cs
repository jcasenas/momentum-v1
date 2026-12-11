using System;
using System.Collections.Generic;
using System.Text;

namespace MomentumCRM.domain.entities
{
    // Master database. Who accepted which version, and when.
    public class TermsAcceptance
    {
        public int TermsAcceptanceId { get; set; }

        public string IdentityUserId { get; set; } = string.Empty;

        public int TermsVersionId { get; set; }

        public DateTime AcceptedAt { get; set; } = DateTime.UtcNow;

        public TermsVersion? TermsVersion { get; set; }

        // ---- Screen-only (ignored in MasterCrmDbContext, never saved). The Admin's "who accepted" list. ----
        public int EmployeeId { get; set; }

        public string? FullName { get; set; }

        public string? Username { get; set; }

        public string? Role { get; set; }

        public int? AcceptedVersion { get; set; }    // null = this person has not accepted any version yet
    }
}