namespace MomentumCRM.domain.enums
{
    // What the notice is about. The first three are overdue-payment notices, in order of seriousness.
    // Never reorder them: the order is used to replace a lower notice with a more serious one.
    public enum NotificationType
    {
        PaymentReminder,    // a payment is overdue: information only
        PausePending,       // overdue long enough that work should pause: the Admin decides
        TerminatePending,   // overdue long enough that the contract could end: the Admin decides
        VoidRequested,      // a Manager asks to void a payment: the Admin approves or rejects
        VoidApproved,       // the Admin approved: information for the Manager
        VoidRejected        // the Admin rejected: information for the Manager
    }
}