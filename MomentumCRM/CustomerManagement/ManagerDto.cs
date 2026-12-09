namespace MomentumCRM.Models
{
    public class ManagerDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? BranchId { get; set; }

        // So a ComboBox shows the name
        public override string ToString()
        {
            return Name;
        }
    }
}