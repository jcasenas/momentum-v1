using System.Collections.Generic;
using MomentumCRM.domain.entities;

namespace MomentumCRM.domain.rules
{
    public static class PaymentPolicyRules
    {
        public static List<string> Validate(PaymentPolicy x)
        {
            var errors = new List<string>();

            if (x.ReminderAfterDays < 1 || x.ReminderAfterDays > 365) errors.Add("The reminder must be between 1 and 365 days.");
            if (x.PauseAfterDays < 1 || x.PauseAfterDays > 365) errors.Add("The pause must be between 1 and 365 days.");
            if (x.TerminateAfterDays < 1 || x.TerminateAfterDays > 365) errors.Add("The termination must be between 1 and 365 days.");
            if (errors.Count > 0) return errors;

            if (x.ReminderAfterDays >= x.PauseAfterDays) errors.Add("The reminder must come before the pause.");
            if (x.PauseAfterDays >= x.TerminateAfterDays) errors.Add("The pause must come before the termination.");
            return errors;
        }
    }
}