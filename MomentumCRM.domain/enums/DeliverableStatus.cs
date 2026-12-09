namespace MomentumCRM.domain.enums
{
    // The production steps, in order. A rejection sends it back one step.
    public enum DeliverableStatus
    {
        Assigned,       // the team is assigned, waiting for the videographer
        Filmed,         // footage submitted, waiting for the editor
        InEditing,
        ForApproval,    // edited video submitted, waiting for the Manager or Admin
        Approved,       // video approved, waiting for the social media manager's caption
        CaptionReview,  // caption and date submitted, waiting for the Manager or Admin
        Scheduled       // done
    }
}