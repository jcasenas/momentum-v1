namespace MomentumCRM.domain.dtos
{
    // The Admin's answer: approve or reject, with a note (required when rejecting)
    public class ReviewRequest
    {
        public bool Approve { get; set; }

        public string? Note { get; set; }
    }
}