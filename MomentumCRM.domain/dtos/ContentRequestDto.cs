using System;
using System.Collections.Generic;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.dtos
{
    // To create or edit a request the screen sends CustomerId, Brief, DueDate and the suggested Platforms. The rest is filled in by the API.
    public class ContentRequestDto
    {
        public int ContentRequestId { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string Brief { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }

        public List<Platform> Platforms { get; set; } = new List<Platform>();     // suggested platforms (optional)

        public ContentRequestStatus Status { get; set; }

        public int RequestedById { get; set; }

        public string RequestedByName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public string? ReviewedByName { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public string? ReviewNote { get; set; }
    }
}