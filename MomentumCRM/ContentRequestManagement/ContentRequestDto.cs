using System;
using System.Collections.Generic;

namespace MomentumCRM.Models
{
    // Status is text: "Pending", "Approved", "Rejected", "Cancelled".
    // To create or edit a request the screen sends CustomerId, Brief, DueDate and the suggested Platforms.
    public class ContentRequestDto
    {
        public int ContentRequestId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Brief { get; set; }
        public DateTime? DueDate { get; set; }
        public List<string> Platforms { get; set; } = new List<string>();   // suggested: "TikTok", "Instagram", "Facebook", "YouTube", "Other"
        public string Status { get; set; }
        public int RequestedById { get; set; }
        public string RequestedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ReviewedByName { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string ReviewNote { get; set; }

        // So a ComboBox shows "Ava Monroe - Summer wellness routine..."
        public override string ToString()
        {
            string brief = (Brief ?? "").Replace("\r", " ").Replace("\n", " ");
            return CustomerName + " - " + (brief.Length > 60 ? brief.Substring(0, 60) + "..." : brief);
        }
    }
}