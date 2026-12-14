using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.session
{
    // Who is logged in and which tenant database they work in. Carried inside the login token.
    // The login answer is this same class with Token and NeedsTerms filled in.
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

        // Only filled in on the login answer
        public string Token { get; set; } = string.Empty;   // sent back on every later request

        public bool NeedsTerms { get; set; }          // the user has not accepted the latest terms yet
    }
}