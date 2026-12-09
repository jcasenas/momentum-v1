using System;
using System.Collections.Generic;

namespace MomentumCRM.Models
{
    public class PaymentLedgerDto
    {
        public List<PaymentDto> Payments { get; set; }
        public decimal CollectedThisMonth { get; set; }
        public decimal AwaitingPayment { get; set; }
        public DateTime? LastRecorded { get; set; }
    }
}