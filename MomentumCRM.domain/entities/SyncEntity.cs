using System;
using System.Collections.Generic;
using System.Text;

namespace MomentumCRM.domain.entities
{
    // Base for records that will later sync between the local database and MonsterASP.
    // SyncId is the same on both sides (the int ids will differ). Sync itself is not built yet.
    public abstract class SyncEntity
    {
        public Guid SyncId { get; set; } = Guid.NewGuid();

        public bool IsSynced { get; set; } = false;   // false = changed locally, not sent yet

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;   // UTC, set on every save
    }
}