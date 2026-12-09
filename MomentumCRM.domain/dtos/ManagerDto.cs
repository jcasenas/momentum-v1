namespace MomentumCRM.domain.dtos
{
    // One row for the Manager dropdown
    public class ManagerDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int? BranchId { get; set; }
    }
}