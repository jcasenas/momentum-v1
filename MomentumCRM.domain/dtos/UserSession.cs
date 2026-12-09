using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.dtos
{
    // Who is logged in and which tenant database they work in. Carried inside the login token.
    public class UserSession
    {
        public int EmployeeId { get; set; }

        public string IdentityUserId { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public Role Role { get; set; }

        public StaffType? StaffType { get; set; }

        public int? BranchId { get; set; }

        public int CompanyId { get; set; }

        public string CompanyCode { get; set; } = string.Empty;   // shown as TENANT C

        public string CompanyName { get; set; } = string.Empty;

        public string CountryCode { get; set; } = "PH";   // the agency's country, for the mobile number format

        public string ServerName { get; set; } = string.Empty;

        public string DatabaseName { get; set; } = string.Empty;

        public bool IsSuperAdmin => Role == Role.SuperAdmin;   // the platform owner, above every agency

        public bool BranchingEnabled { get; set; }   // the tenant has active branches
    }
}