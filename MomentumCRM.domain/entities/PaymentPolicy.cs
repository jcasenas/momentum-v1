using System;
using System.Collections.Generic;
using System.Text;

namespace MomentumCRM.domain.entities
{
    // One row per agency: how many days overdue a payment is before each step. The common defaults are 7, 30 and 60.
    public class PaymentPolicy : SyncEntity
    {
        public int PaymentPolicyId { get; set; }

        public int ReminderAfterDays { get; set; } = 7;      // remind the Admin

        public int PauseAfterDays { get; set; } = 30;        // ask the Admin to pause the customer's work

        public int TerminateAfterDays { get; set; } = 60;    // ask the Admin to end the contract
    }
}
