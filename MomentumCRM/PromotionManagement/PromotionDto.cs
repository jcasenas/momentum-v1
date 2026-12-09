using System;

namespace MomentumCRM.Models
{
    public class PromotionDto
    {
        public int PromotionId { get; set; }
        public string Name { get; set; }
        public decimal PercentOff { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? RetainerTierId { get; set; }
        public string TierName { get; set; }
        public bool IsActive { get; set; }

        // So a ComboBox shows "Summer Bundle (10% off)". Id 0 is the "(no promotion)" row.
        public override string ToString()
        {
            return PromotionId == 0 ? Name : Name + " (" + PercentOff.ToString("0.##") + "% off)";
        }
    }
}