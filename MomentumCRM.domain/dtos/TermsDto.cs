using System;

namespace MomentumCRM.domain.dtos
{
    // The latest Terms and Conditions, and whether the logged-in user has accepted them
    public class TermsDto
    {
        public int Version { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Body { get; set; } = string.Empty;

        public DateTime PublishedAt { get; set; }

        public bool AcceptedByMe { get; set; }
    }
}