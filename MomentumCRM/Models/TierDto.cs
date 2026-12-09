namespace MomentumCRM.Models
{
    public class TierDto
    {
        public int RetainerTierId { get; set; }
        public string Name { get; set; }
        public decimal MonthlyFee { get; set; }
        public int VideosPerMonth { get; set; }
        public bool IsActive { get; set; }
        public bool IsArchived { get; set; }
    }
}