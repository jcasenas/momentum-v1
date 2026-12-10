using System;
using System.Collections.Generic;
using MomentumCRM.domain.entities;

namespace MomentumCRM.domain.dtos
{
    // The whole Payments page: the three numbers on top and every ledger row.
    // Kept as a small result class because the totals are computed, not stored.
    public class PaymentLedgerDto
    {
        public List<Payment> Payments { get; set; } = new List<Payment>();

        public decimal CollectedThisMonth { get; set; }

        public decimal AwaitingPayment { get; set; }

        public DateTime? LastRecorded { get; set; }
    }
}