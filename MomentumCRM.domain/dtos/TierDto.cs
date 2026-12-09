namespace MomentumCRM.domain.dtos
{
    public class TierDto
    {
        public int RetainerTierId { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal MonthlyFee { get; set; }

        public int VideosPerMonth { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsArchived { get; set; }
    }
}