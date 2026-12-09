using MomentumCRM.Helpers;

namespace MomentumCRM.Models
{
    public class RetainerOptionDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string TierName { get; set; }
        public decimal ExpectedAmount { get; set; }

        // So a ComboBox shows "Ava Monroe - Growth (PHP 27,000.00)"
        public override string ToString()
        {
            return CustomerName + " - " + TierName + " (" + Painter.Money(ExpectedAmount) + ")";
        }
    }
}