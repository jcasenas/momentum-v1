using System;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.dtos
{
    // A row of the payment ledger. To record a payment the screen sends RetainerId, ForMonth, Amount and PaidDate.
    public class PaymentDto
    {
        public int PaymentId { get; set; }              // 0 for a Pending row (not saved yet)

        public int RetainerId { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string TierName { get; set; } = string.Empty;

        public DateTime ForMonth { get; set; }

        public decimal Amount { get; set; }

        public DateTime? PaidDate { get; set; }

        public string? RecordedByName { get; set; }

        public PaymentStatus Status { get; set; }

        // A Manager's request to void, waiting for the Admin
        public bool VoidRequested { get; set; }

        public string? VoidRequestedByName { get; set; }

        public DateTime? VoidRequestedAt { get; set; }

        public string? VoidRequestReason { get; set; }

        // Once voided: who, when and why
        public string? VoidedByName { get; set; }

        public DateTime? VoidedAt { get; set; }

        public string? VoidReason { get; set; }
    }

    // The body of "void", "ask to void" and "reject a void request"
    public class VoidReasonDto
    {
        public string Reason { get; set; } = string.Empty;
    }
}