using System;

namespace MomentumCRM.domain.dtos
{
    // A payment that is late: the oldest unpaid month of one retainer
    public class OverdueDto
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public int RetainerId { get; set; }

        public DateTime ForMonth { get; set; }

        public decimal Amount { get; set; }

        public int DaysOverdue { get; set; }

        public string Stage { get; set; } = "None";      // None, Reminder, Pause or Terminate (by the agency's policy)

        public bool IsLapsePaused { get; set; }          // the retainer is paused because of this lateness
    }
}
