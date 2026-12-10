using System;
using System.Collections.Generic;
using System.Text;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // One recorded payment of a retainer for one month. A mistake is corrected by voiding it and recording it again.
    // An Admin voids at once. A Manager only asks: the request waits (VoidRequested...) until the Admin approves or rejects it.
    public class Payment : SyncEntity
    {
        public int PaymentId { get; set; }

        public int RetainerId { get; set; }

        public DateTime ForMonth { get; set; }          // always the first day of the month

        public decimal Amount { get; set; }

        public DateTime PaidDate { get; set; } = DateTime.UtcNow.Date;

        public int RecordedById { get; set; }

        public PaymentStatus Status { get; set; } = PaymentStatus.Paid;

        // ---- a Manager's request to void (waiting while Status is still Paid) ----
        public int? VoidRequestedById { get; set; }

        public DateTime? VoidRequestedAt { get; set; }

        public string? VoidRequestReason { get; set; }

        // ---- the void itself (Status is Voided): who, when and why ----
        public int? VoidedById { get; set; }            // the Admin who voided it or approved the request

        public DateTime? VoidedAt { get; set; }

        public string? VoidReason { get; set; }

        public Retainer? Retainer { get; set; }

        public Employee? RecordedBy { get; set; }

        public Employee? VoidRequestedBy { get; set; }

        public Employee? VoidedBy { get; set; }

        // ---- for the screen only: filled in by the API, never saved (EF ignores them) ----
        public int? CustomerId { get; set; }

        public string? CustomerName { get; set; }

        public string? TierName { get; set; }

        public string? RecordedByName { get; set; }

        public bool VoidRequested { get; set; }         // a Manager asked to void and the Admin has not decided yet

        public string? VoidRequestedByName { get; set; }

        public string? VoidedByName { get; set; }

        // ---- only filled in for late payments (the overdue list) ----
        public int DaysOverdue { get; set; }

        public string? Stage { get; set; }              // None, Reminder, Pause or Terminate (by the agency's policy)

        public bool IsLapsePaused { get; set; }         // the retainer is paused because of this lateness

        // So a ComboBox shows "Ava Monroe - Growth (PHP 27,000.00)" when a row stands for what a retainer should pay
        public override string ToString()
        {
            return (CustomerName ?? "") + " - " + (TierName ?? "") + " (PHP " + Amount.ToString("N2") + ")";
        }
    }
}