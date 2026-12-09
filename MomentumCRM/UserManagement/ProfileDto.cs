namespace MomentumCRM.Models
{
    // The logged-in person's own details, shown on the Profile page
    public class ProfileDto
    {
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public string StaffType { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public string BranchName { get; set; }
        public string CompanyName { get; set; }
    }
}