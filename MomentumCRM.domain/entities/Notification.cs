using System;
using System.Collections.Generic;
using System.Text;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // A notice about an overdue payment (for the Admin) or about a payment void request. Pause, termination and void-request
    // notices wait for the Admin's decision. RecipientId is null for the Admin, or the Manager the notice is meant for.
    // There is at most one notice of each type for a retainer and month, so the Admin is never flooded.
    public class Notification : SyncEntity
    {
        public int NotificationId { get; set; }

        public NotificationType Type { get; set; }

        public NotificationStatus Status { get; set; } = NotificationStatus.Open;

        public int CustomerId { get; set; }

        public int RetainerId { get; set; }

        public DateTime ForMonth { get; set; }          // the month that is overdue (first day)

        public int DaysOverdue { get; set; }            // when the notice was raised

        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; }

        public int? RecipientId { get; set; }           // null = the Admin(s). Set for a Manager's void-request answer.

        public int? PaymentId { get; set; }             // the payment a void notice is about

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int? ResolvedById { get; set; }          // the Admin who approved or dismissed it

        public DateTime? ResolvedAt { get; set; }

        public Customer? Customer { get; set; }

        public Retainer? Retainer { get; set; }

        public Employee? ResolvedBy { get; set; }

        public Employee? Recipient { get; set; }

        public Payment? Payment { get; set; }

        // ---- for the screen only: filled in by the API, never saved (EF ignores them) ----
        public string? CustomerName { get; set; }

        public string? ResolvedByName { get; set; }
    }
}