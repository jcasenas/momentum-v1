using System;
using System.Collections.Generic;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.dtos
{
    // To create or edit a deliverable the screen sends ContentRequestId, Platforms (just the platform names), Title and the three team ids.
    public class DeliverableDto
    {
        public int DeliverableId { get; set; }

        public int ContentRequestId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string Brief { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }

        public List<DeliverablePlatformDto> Platforms { get; set; } = new List<DeliverablePlatformDto>();

        public string? Title { get; set; }

        public int VideographerId { get; set; }

        public string VideographerName { get; set; } = string.Empty;

        public int EditorId { get; set; }

        public string EditorName { get; set; } = string.Empty;

        public int SocialMediaManagerId { get; set; }

        public string SocialMediaManagerName { get; set; } = string.Empty;

        public string? RawFootageLink { get; set; }

        public string? EditedVideoLink { get; set; }

        // A summary for lists: the first caption written, and the earliest posting time
        public string? Caption { get; set; }

        public DateTime? ScheduledDate { get; set; }

        public DeliverableStatus Status { get; set; }

        public string? ReviewNote { get; set; }

        public DateTime UpdatedAt { get; set; }
    }

    // One platform of a deliverable. Caption and PostAt are empty until the caption step.
    public class DeliverablePlatformDto
    {
        public Platform Platform { get; set; }

        public string? Caption { get; set; }

        public DateTime? PostAt { get; set; }
    }

    public class DeliverableActionRequest
    {
        public DeliverableAction Action { get; set; }

        public string? Link { get; set; }

        // SubmitCaption: one entry for each platform of the deliverable, with its caption and posting date and time
        public List<DeliverablePlatformDto>? Platforms { get; set; }

        public string? Note { get; set; }
    }

    // One row for the team dropdowns
    public class StaffOptionDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public StaffType? StaffType { get; set; }
    }
}