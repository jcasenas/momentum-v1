namespace MomentumCRM.domain.enums
{
    // Which email a customer was sent about an overdue payment, in order of seriousness
    public enum ReminderStage
    {
        Reminder,     // a friendly reminder (the agency's reminder day, 7 by default)
        FollowUp,     // the second reminder, a week after the first, while still before the pause
        Paused,       // work on the account was paused (the Admin approved it)
        Terminated    // the agreement was ended (the Admin approved it)
    }
}