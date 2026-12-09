namespace MomentumCRM.domain.enums
{
    public enum ContentRequestStatus
    {
        Pending,      // waiting for the Admin to approve or reject
        Approved,
        Rejected,
        Cancelled     // withdrawn by whoever requested it
    }
}