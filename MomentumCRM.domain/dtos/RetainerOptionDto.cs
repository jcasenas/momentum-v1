namespace MomentumCRM.domain.dtos
{
    // One row for the retainer dropdown when recording a payment
    public class RetainerOptionDto
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string TierName { get; set; } = string.Empty;

        public decimal ExpectedAmount { get; set; }     // tier fee minus the promotion, if any
    }
}