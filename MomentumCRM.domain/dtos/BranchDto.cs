namespace MomentumCRM.domain.dtos
{
    // A branch. The dropdowns only use Id and Name; the Settings screen uses all of it.
    public class BranchDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Location { get; set; }

        public bool IsActive { get; set; } = true;

        public int Users { get; set; }          // active users in the branch (Settings list only)

        public int Customers { get; set; }      // customers in the branch who haven't churned (Settings list only)
    }
}