using System;

namespace MomentumCRM.Models
{
    // Status is text: "Active", "Paused", "Cancelled"
    public class RetainerDto
    {
        public int RetainerId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int RetainerTierId { get; set; }
        public string TierName { get; set; }
        public decimal MonthlyFee { get; set; }
        public int? PromotionId { get; set; }
        public string PromotionName { get; set; }
        public decimal? PercentOff { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; }
        public bool IsArchived { get; set; }
    }
}