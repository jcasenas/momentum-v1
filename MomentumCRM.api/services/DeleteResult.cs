namespace MomentumCRM.api.services
{
    // The outcome of removing a record, used by the controllers that still allow deleting (tiers, retainers, users)
    public enum DeleteResult
    {
        Deleted,
        NotFound,
        InUse      // the record is still referenced by other records
    }
}