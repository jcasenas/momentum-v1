namespace MomentumCRM.domain.enums
{
    // What someone can do to a deliverable. The API checks who may do which.
    public enum DeliverableAction
    {
        SubmitFootage,   // Videographer: Assigned -> Filmed
        StartEditing,    // Editor: Filmed -> InEditing
        SubmitEdit,      // Editor: InEditing -> ForApproval
        ApproveVideo,    // Manager/Admin: ForApproval -> Approved
        RejectVideo,     // Manager/Admin: ForApproval -> InEditing (note required)
        SubmitCaption,   // Social media manager: Approved -> CaptionReview
        ApproveCaption,  // Manager/Admin: CaptionReview -> Scheduled
        RejectCaption    // Manager/Admin: CaptionReview -> Approved (note required)
    }
}