using System;
using System.Collections.Generic;
using System.Text;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // Tenant database. The person's profile inside the agency.
    // The password lives in the Master database (Identity), linked by IdentityUserId.
    public class Employee : SyncEntity
    {
        public int EmployeeId { get; set; }

        public string IdentityUserId { get; set; } = string.Empty;

        public int? BranchId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? MobileNumber { get; set; }    // saved in the agency country's format, e.g. +63 932 342 1028

        public Role Role { get; set; }

        public StaffType? StaffType { get; set; }   // Staff only

        public bool IsActive { get; set; } = true;

        // Soft delete: an archived user is also inactive, can't sign in and can't be edited. Their history stays. An Admin can restore them.
        public bool IsArchived { get; set; }

        public Branch? Branch { get; set; }

        // Screen-only fields. Not saved (ignored in TenantCrmDbContext).
        // Username: in lists the full login name ("c.maria"); when adding only the part after the agency prefix.
        public string? Username { get; set; }

        // Only sent by the client when adding a user. Never returned, never saved here (it goes to Identity in Master).
        public string? Password { get; set; }

        // Only sent when a person changes their own password (Password is then the new one). Never returned, never saved.
        public string? CurrentPassword { get; set; }

        public string? BranchName { get; set; }

        public string? CompanyName { get; set; }     // Profile page
    }
}