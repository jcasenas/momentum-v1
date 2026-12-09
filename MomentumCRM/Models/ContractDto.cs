using System;

namespace MomentumCRM.Models
{
    // Status is text: "Active", "Expired", "Terminated"
    public class ContractDto
    {
        public int ContractId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int Version { get; set; }
        public DateTime SignedDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string Status { get; set; }
        public bool IsArchived { get; set; }
    }
}