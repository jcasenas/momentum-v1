using System;
using System.Collections.Generic;
using System.Text;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    public class Customer : SyncEntity
    {
        public int CustomerId { get; set; }

        public int? BranchId { get; set; }

        public int? ManagerId { get; set; }          // null until a manager is assigned (Prospects)

        public string Name { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? MobileNumber { get; set; }

        public string? InternalNotes { get; set; }       // free text about the customer, staff only

        public bool IsArchived { get; set; }             // archived customers are hidden, never deleted

        public ContentType ContentType { get; set; }

        public CustomerStatus Status { get; set; } = CustomerStatus.Prospect;

        public DateTime DateAdded { get; set; } = DateTime.UtcNow.Date;

        public Branch? Branch { get; set; }

        public Employee? Manager { get; set; }

        // ---- for the screen only: filled in by the API, never saved (EF ignores them) ----
        public string? BranchName { get; set; }

        public string? ManagerName { get; set; }

        public string? TierName { get; set; }           // the tier of the customer's Active retainer

        public DateTime? ContractExpiry { get; set; }   // expiry of the customer's Active contract
    }
}