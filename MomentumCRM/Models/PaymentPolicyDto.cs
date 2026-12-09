namespace MomentumCRM.Models
{
    // How many days overdue a payment is before each step of the lapse policy
    public class PaymentPolicyDto
    {
        public int ReminderAfterDays { get; set; }
        public int PauseAfterDays { get; set; }
        public int TerminateAfterDays { get; set; }
    }
}
