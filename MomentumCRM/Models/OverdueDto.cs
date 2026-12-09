using System;

namespace MomentumCRM.Models
{
    // A late payment. Stage is "None", "Reminder", "Pause" or "Terminate".
    public class OverdueDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int RetainerId { get; set; }
        public DateTime ForMonth { get; set; }
        public decimal Amount { get; set; }
        public int DaysOverdue { get; set; }
        public string Stage { get; set; }
        public bool IsLapsePaused { get; set; }
    }
}
