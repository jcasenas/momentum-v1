using System;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.dtos
{
    // A customer as the Customers screen sends and receives it
    public class CustomerDto
    {
        public int CustomerId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? MobileNumber { get; set; }

        public string? InternalNotes { get; set; }

        public ContentType ContentType { get; set; }

        public CustomerStatus Status { get; set; } = CustomerStatus.Prospect;

        public int? BranchId { get; set; }

        public string? BranchName { get; set; }

        public int? ManagerId { get; set; }

        public string? ManagerName { get; set; }

        public DateTime DateAdded { get; set; }

        public string? TierName { get; set; }           // tier of the Active retainer

        public DateTime? ContractExpiry { get; set; }   // expiry of the Active contract

        public bool IsArchived { get; set; }
    }
}