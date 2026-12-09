using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.dtos
{
    // A team member as the Users screen sends and receives it.
    // When adding, Username is only the part after the agency prefix ("videographer2", saved as "c.videographer2")
    // and Password is required. In lists Username is the full login name and Password is empty.
    public class UserDto
    {
        public int EmployeeId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string? Password { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? MobileNumber { get; set; }

        public Role Role { get; set; } = Role.Staff;

        public StaffType? StaffType { get; set; }

        public int? BranchId { get; set; }

        public string? BranchName { get; set; }

        public bool IsActive { get; set; } = true;
    }
}