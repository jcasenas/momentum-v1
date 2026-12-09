using System;

namespace MomentumCRM.Models
{
    // Matches the API's CustomerDto. ContentType and Status are text: "Fashion", "Active".
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public string InternalNotes { get; set; }
        public string ContentType { get; set; }
        public string Status { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public int? ManagerId { get; set; }
        public string ManagerName { get; set; }
        public DateTime DateAdded { get; set; }
        public string TierName { get; set; }
        public DateTime? ContractExpiry { get; set; }
        public bool IsArchived { get; set; }
    }
}