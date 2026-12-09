using System;
using System.Collections.Generic;
using System.Linq;

namespace MomentumCRM.Models
{
    // Status is text: "Assigned", "Filmed", "InEditing", "ForApproval", "Approved", "CaptionReview", "Scheduled".
    // A deliverable is posted on one or more platforms; each has its own caption and posting date and time.
    public class DeliverableDto
    {
        public int DeliverableId { get; set; }
        public int ContentRequestId { get; set; }
        public string CustomerName { get; set; }
        public string Brief { get; set; }
        public DateTime? DueDate { get; set; }
        public List<DeliverablePlatformDto> Platforms { get; set; } = new List<DeliverablePlatformDto>();
        public string Title { get; set; }
        public int VideographerId { get; set; }
        public string VideographerName { get; set; }
        public int EditorId { get; set; }
        public string EditorName { get; set; }
        public int SocialMediaManagerId { get; set; }
        public string SocialMediaManagerName { get; set; }
        public string RawFootageLink { get; set; }
        public string EditedVideoLink { get; set; }
        public string Caption { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public string Status { get; set; }
        public string ReviewNote { get; set; }
        public DateTime UpdatedAt { get; set; }

        // "TikTok, Instagram, Facebook"
        public string PlatformNames()
        {
            if (Platforms == null) return "";
            return string.Join(", ", Platforms.Select(p => p.Platform));
        }
    }

    // Platform is text: "TikTok", "Instagram", "Facebook", "YouTube", "Other".
    public class DeliverablePlatformDto
    {
        public string Platform { get; set; }
        public string Caption { get; set; }
        public DateTime? PostAt { get; set; }
    }

    public class StaffOption
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string StaffType { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}