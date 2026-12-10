using System;
using System.Collections.Generic;
using MomentumCRM.domain.entities;

namespace MomentumCRM.Models
{
    // The Payments page: the totals (computed by the API) and every ledger row
    public class PaymentLedgerDto
    {
        public List<Payment> Payments { get; set; }
        public decimal CollectedThisMonth { get; set; }
        public decimal AwaitingPayment { get; set; }
        public DateTime? LastRecorded { get; set; }
    }
}