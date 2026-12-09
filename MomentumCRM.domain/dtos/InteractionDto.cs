using System;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.dtos
{
    // What travels between the screens and the API for Inquiries, Complaints and Feedback.
    // The screen sends CustomerId, Rating, Subject, Details, Status and ResolutionNote. The rest is filled in by the API.
    public class InteractionDto
    {
        public int InteractionId { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public InteractionType Type { get; set; }

        public Sentiment? Sentiment { get; set; }

        public int? Rating { get; set; }

        public string Subject { get; set; } = string.Empty;

        public string? Details { get; set; }

        public InteractionStatus Status { get; set; } = InteractionStatus.Open;

        public int LoggedById { get; set; }

        public string LoggedByName { get; set; } = string.Empty;

        public DateTime DateLogged { get; set; }

        public string? ResolvedByName { get; set; }

        public DateTime? ResolvedAt { get; set; }

        public string? ResolutionNote { get; set; }

        public bool IsArchived { get; set; }
    }
}