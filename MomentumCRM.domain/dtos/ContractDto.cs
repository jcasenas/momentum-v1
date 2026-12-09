using System;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.dtos
{
    public class ContractDto
    {
        public int ContractId { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public int Version { get; set; }

        public DateTime SignedDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        public ContractStatus Status { get; set; } = ContractStatus.Active;

        public bool IsArchived { get; set; }
    }
}