using System;
using System.Collections.Generic;
using System.Text;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // One table for Inquiry, Feedback and Complaint (a Feedback with Negative sentiment)
    public class CustomerInteraction : SyncEntity
    {
        public int InteractionId { get; set; }

        public int CustomerId { get; set; }

        public InteractionType Type { get; set; }

        public Sentiment? Sentiment { get; set; }    // Feedback only

        public int? Rating { get; set; }             // 1 to 5, Feedback only (complaints have none)

        public string Subject { get; set; } = string.Empty;

        public string? Details { get; set; }

        public InteractionStatus Status { get; set; } = InteractionStatus.Open;

        public int LoggedById { get; set; }

        public DateTime DateLogged { get; set; } = DateTime.UtcNow;

        public int? ResolvedById { get; set; }

        public DateTime? ResolvedAt { get; set; }

        public string? ResolutionNote { get; set; }

        public bool IsArchived { get; set; }         // archived records are hidden, never deleted

        public Customer? Customer { get; set; }

        public Employee? LoggedBy { get; set; }

        public Employee? ResolvedBy { get; set; }

        // ---- for the screen only: filled in by the API, never saved (EF ignores them) ----
        public string? CustomerName { get; set; }

        public string? LoggedByName { get; set; }

        public string? ResolvedByName { get; set; }
    }
}