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
    }
}