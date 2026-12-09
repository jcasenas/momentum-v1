namespace MomentumCRM.domain.enums
{
    // The three data collections the screens work with. All are saved in CustomerInteractions:
    // Inquiry = Type Inquiry | Complaint = Type Feedback + Negative | Feedback = Type Feedback + Positive
    public enum InteractionKind
    {
        Inquiry,
        Complaint,
        Feedback
    }

    public static class InteractionKindExtensions
    {
        public static InteractionType ToType(this InteractionKind kind)
        {
            return kind == InteractionKind.Inquiry ? InteractionType.Inquiry : InteractionType.Feedback;
        }

        public static Sentiment? ToSentiment(this InteractionKind kind)
        {
            switch (kind)
            {
                case InteractionKind.Complaint: return Sentiment.Negative;
                case InteractionKind.Feedback: return Sentiment.Positive;
                default: return null;
            }
        }
    }
}