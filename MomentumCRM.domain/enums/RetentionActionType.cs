namespace MomentumCRM.domain.enums
{
    // What was done to a customer's retainer through Open Retention
    public enum RetentionActionType
    {
        Offered,
        Removed,
        Emailed,       // the customer was emailed about the offer
        EmailFailed    // the email could not be sent (no address, or the email service refused it)
    }
}