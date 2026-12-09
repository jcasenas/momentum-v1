using System;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // One platform a deliverable is posted on, with its own caption and posting date and time.
    // (A video is shot, edited and approved once; each platform gets its own caption and time, which may be the same.)
    public class DeliverablePlatform : SyncEntity
    {
        public int DeliverablePlatformId { get; set; }

        public int DeliverableId { get; set; }

        public Platform Platform { get; set; }

        public string? Caption { get; set; }

        public DateTime? PostAt { get; set; }           // local date and time it will be posted

        public Deliverable? Deliverable { get; set; }
    }
}