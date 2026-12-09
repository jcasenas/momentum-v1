namespace MomentumCRM.domain.enums
{
    // Paid and Voided are saved. Pending is never saved: the ledger shows it for an Active retainer
    // that has no payment recorded for the current month yet.
    public enum PaymentStatus
    {
        Pending,
        Paid,
        Voided
    }
}