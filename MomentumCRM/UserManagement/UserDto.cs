namespace MomentumCRM.Models
{
    // Role and StaffType are text: "Manager", "SocialMediaManager".
    // When adding, Username is only the part after the agency prefix and Password is required.
    public class UserDto
    {
        public int EmployeeId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public string Role { get; set; }
        public string StaffType { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public bool IsActive { get; set; }
    }
}