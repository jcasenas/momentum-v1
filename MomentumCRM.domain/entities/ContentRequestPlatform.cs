using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.entities
{
    // A platform the brief suggests. The production team can still change them when they make the deliverable.
    public class ContentRequestPlatform : SyncEntity
    {
        public int ContentRequestPlatformId { get; set; }

        public int ContentRequestId { get; set; }

        public Platform Platform { get; set; }

        public ContentRequest? ContentRequest { get; set; }
    }
}