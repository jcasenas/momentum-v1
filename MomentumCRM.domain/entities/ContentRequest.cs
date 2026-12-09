using System;
using System.Collections.Generic;
using System.Text;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // A brief from a customer that must be approved before it moves into production
    public class ContentRequest : SyncEntity
    {
        public int ContentRequestId { get; set; }

        public int CustomerId { get; set; }

        public int RequestedById { get; set; }

        public string Brief { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }

        public ContentRequestStatus Status { get; set; } = ContentRequestStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int? ReviewedById { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public string? ReviewNote { get; set; }      // the reason when rejected

        public Customer? Customer { get; set; }

        public Employee? RequestedBy { get; set; }

        public Employee? ReviewedBy { get; set; }

        public List<ContentRequestPlatform> Platforms { get; set; } = new List<ContentRequestPlatform>();   // suggested platforms
    }
}