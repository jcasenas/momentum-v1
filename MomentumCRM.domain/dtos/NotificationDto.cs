using System;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.dtos
{
    public class NotificationDto
    {
        public int NotificationId { get; set; }

        public NotificationType Type { get; set; }

        public NotificationStatus Status { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public int RetainerId { get; set; }

        public int? PaymentId { get; set; }

        public DateTime ForMonth { get; set; }

        public int DaysOverdue { get; set; }

        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? ResolvedByName { get; set; }

        public DateTime? ResolvedAt { get; set; }
    }
}