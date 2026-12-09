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

        public Branch? Branch { get; set; }
    }
}