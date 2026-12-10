using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // One video made from an approved content request by a three-person production team.
    // It can be posted on several platforms: each one is a DeliverablePlatform with its own caption and posting time.
    // The screen works with this class directly (there is no separate DTO).
    public class Deliverable : SyncEntity
    {
        public int DeliverableId { get; set; }

        public int ContentRequestId { get; set; }

        public string? Title { get; set; }

        public int VideographerId { get; set; }

        public int EditorId { get; set; }

        public int SocialMediaManagerId { get; set; }

        public string? RawFootageLink { get; set; }

        public string? EditedVideoLink { get; set; }

        public DeliverableStatus Status { get; set; } = DeliverableStatus.Assigned;

        public string? ReviewNote { get; set; }     // why it was sent back, until the next submission

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ContentRequest? ContentRequest { get; set; }

        public Employee? Videographer { get; set; }

        public Employee? Editor { get; set; }

        public Employee? SocialMediaManager { get; set; }

        public List<DeliverablePlatform> Platforms { get; set; } = new List<DeliverablePlatform>();

        // For the screen. The API fills these in; they are not saved in the database (ignored in OnModelCreating).
        public string? CustomerName { get; set; }

        public string? Brief { get; set; }

        public DateTime? DueDate { get; set; }

        public string? VideographerName { get; set; }

        public string? EditorName { get; set; }

        public string? SocialMediaManagerName { get; set; }

        public string? Caption { get; set; }              // the first caption written, for lists

        public DateTime? ScheduledDate { get; set; }      // the earliest posting time, for lists

        // "TikTok, Instagram, Facebook"
        public string PlatformNames()
        {
            if (Platforms == null) return "";
            return string.Join(", ", Platforms.Select(p => p.Platform.ToString()));
        }
    }
}