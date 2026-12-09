namespace MomentumCRM.Models
{
    public class BranchDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public bool IsActive { get; set; }
        public int Users { get; set; }
        public int Customers { get; set; }

        // So a ComboBox shows the name
        public override string ToString()
        {
            return Name;
        }
    }
}