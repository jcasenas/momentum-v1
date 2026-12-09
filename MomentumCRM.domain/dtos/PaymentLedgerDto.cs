using System;
using System.Collections.Generic;

namespace MomentumCRM.domain.dtos
{
    // The whole Payments page: the three numbers on top and every ledger row
    public class PaymentLedgerDto
    {
        public List<PaymentDto> Payments { get; set; } = new List<PaymentDto>();

        public decimal CollectedThisMonth { get; set; }

        public decimal AwaitingPayment { get; set; }

        public DateTime? LastRecorded { get; set; }
    }
}