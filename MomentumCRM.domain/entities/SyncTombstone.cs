using System;

namespace MomentumCRM.domain.entities
{
    // Remembers that a synced row was deleted, so the delete can reach the other database.
    // Rows are removed with a plain DELETE, so without this the other side would never learn about it.
    public class SyncTombstone
    {
        public int TombstoneId { get; set; }

        public string TableName { get; set; } = string.Empty;

        public Guid RowSyncId { get; set; }

        public DateTime DeletedAt { get; set; } = DateTime.UtcNow;

        public bool IsSynced { get; set; }
    }
}