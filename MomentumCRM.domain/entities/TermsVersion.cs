using System;
using System.Collections.Generic;
using System.Text;

namespace MomentumCRM.domain.entities
{
    // Master database. One published version of the Terms and Conditions. Everyone accepts the latest one.
    public class TermsVersion
    {
        public int TermsVersionId { get; set; }

        public int Version { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;

        // Screen-only (ignored in MasterCrmDbContext, never saved)
        public int AcceptedCount { get; set; }       // Super Admin list: how many people accepted this version

        public bool AcceptedByMe { get; set; }       // the logged-in user has accepted this version
    }
}