using System;
using System.Collections.Generic;
using System.Text;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // Master database. One row per period an agency has a plan. The latest one is the current subscription.
    public class CompanySubscription
    {
        public int CompanySubscriptionId { get; set; }

        public int CompanyId { get; set; }

        public int SubscriptionPlanId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;

        public Company? Company { get; set; }

        public SubscriptionPlan? Plan { get; set; }
    }
}