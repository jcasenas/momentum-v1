using System;

namespace MomentumCRM.Models
{
    // Type is "PaymentReminder", "PausePending", "TerminatePending", "VoidRequested", "VoidApproved" or "VoidRejected".
    // Status is "Open", "Approved", "Dismissed" or "Resolved".
    public class NotificationDto
    {
        public int NotificationId { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int RetainerId { get; set; }
        public int? PaymentId { get; set; }
        public DateTime ForMonth { get; set; }
        public int DaysOverdue { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ResolvedByName { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }
}