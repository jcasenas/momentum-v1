using System;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // Master database. An agency Admin asks to change plan or to cancel. The system administrator approves or declines.
    // Upgrade: starts when approved. Downgrade and cancellation: start when the paid period ends.
    public class SubscriptionRequest
    {
        public int SubscriptionRequestId { get; set; }

        public int CompanyId { get; set; }

        public int CompanySubscriptionId { get; set; }      // the period it was sent for

        public int CurrentPlanId { get; set; }

        public int? RequestedPlanId { get; set; }           // null for a cancellation

        public SubscriptionRequestType Type { get; set; }

        public SubscriptionRequestStatus Status { get; set; } = SubscriptionRequestStatus.Pending;

        public string? Reason { get; set; }

        public string RequestedBy { get; set; } = string.Empty;

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        public string? DecidedBy { get; set; }

        public DateTime? DecidedAt { get; set; }

        public string? DecisionNote { get; set; }

        public DateTime? AppliedAt { get; set; }            // when the plan really changed (null while an approved one is still waiting)

        public Company? Company { get; set; }

        public SubscriptionPlan? CurrentPlan { get; set; }

        public SubscriptionPlan? RequestedPlan { get; set; }

        public CompanySubscription? Subscription { get; set; }

        // ---- Screen-only (ignored in MasterCrmDbContext, never saved) ----
        public string? AgencyName { get; set; }

        public string? AgencyCode { get; set; }

        public string? CurrentPlanName { get; set; }

        public string? RequestedPlanName { get; set; }

        public DateTime? PeriodEnd { get; set; }            // when the paid period ends
    }
}