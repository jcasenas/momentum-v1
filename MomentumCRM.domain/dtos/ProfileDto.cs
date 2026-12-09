namespace MomentumCRM.domain.dtos
{
    // The logged-in person's own details, shown on the Profile page
    public class ProfileDto
    {
        public string FullName { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string? StaffType { get; set; }

        public string? Email { get; set; }

        public string? MobileNumber { get; set; }

        public string? BranchName { get; set; }

        public string CompanyName { get; set; } = string.Empty;
    }
}