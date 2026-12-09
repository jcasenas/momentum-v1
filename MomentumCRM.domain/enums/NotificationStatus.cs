namespace MomentumCRM.domain.enums
{
    public enum NotificationStatus
    {
        Open,       // waiting for the Admin
        Approved,   // the Admin said yes and the pause or termination was carried out
        Dismissed,  // the Admin said no (or "noted" for a reminder)
        Resolved    // closed by the system: the payment came in, or a more serious notice replaced it
    }
}
