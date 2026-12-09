using System;

namespace MomentumCRM.Models
{
    // Matches the API's InteractionDto. Type, Sentiment and Status are text: "Inquiry", "Negative", "InProgress".
    public class InteractionDto
    {
        public int InteractionId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Type { get; set; }
        public string Sentiment { get; set; }
        public int? Rating { get; set; }
        public string Subject { get; set; }
        public string Details { get; set; }
        public string Status { get; set; }
        public int LoggedById { get; set; }
        public string LoggedByName { get; set; }
        public DateTime DateLogged { get; set; }
        public string ResolvedByName { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string ResolutionNote { get; set; }
        public bool IsArchived { get; set; }
    }
}