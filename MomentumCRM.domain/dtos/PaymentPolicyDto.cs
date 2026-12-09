namespace MomentumCRM.domain.dtos
{
    public class PaymentPolicyDto
    {
        public int ReminderAfterDays { get; set; } = 7;

        public int PauseAfterDays { get; set; } = 30;

        public int TerminateAfterDays { get; set; } = 60;
    }
}
