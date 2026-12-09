namespace MomentumCRM.domain.dtos
{
    // What the logged-in agency's plan includes
    public class FeaturesDto
    {
        public bool BusinessIntelligence { get; set; } = true;   // Dashboard and Reports

        public bool Branching { get; set; }                      // the plan allows branches
    }
}