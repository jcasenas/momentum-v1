using System;
using System.Collections.Generic;
using System.Text;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // One email about an overdue payment, sent or not. Rows are only added, so the history shows every attempt.
    // SentById is empty when the daily check sent it by itself.
    public class PaymentReminder : SyncEntity
    {
        public int PaymentReminderId { get; set; }

        public int RetainerId { get; set; }

        public int CustomerId { get; set; }

        public DateTime ForMonth { get; set; }          // the overdue month (first day)

        public ReminderStage Stage { get; set; }

        public int DaysOverdue { get; set; }            // when the email was sent

        public string? SentToEmail { get; set; }        // the customer's address (a test address may have received it instead)

        public bool IsSent { get; set; }                // false = Brevo refused it, or the customer has no email

        public string? Error { get; set; }

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public int? SentById { get; set; }              // null = the daily check

        public Employee? SentBy { get; set; }

        // Screen-only field, filled in by the API. Not saved (ignored in TenantCrmDbContext).
        public string? SentByName { get; set; }
    }
}