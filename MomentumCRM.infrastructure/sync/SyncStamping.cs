using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;

namespace MomentumCRM.infrastructure.sync
{
    // Called from SaveChanges of both contexts. Marks every changed row as "not synced yet" with a fresh
    // UpdatedAt (UTC), and records a tombstone for every deleted row. Works for rows that inherit SyncEntity
    // and for the Master tables, which carry SyncId / UpdatedAt / IsSynced as shadow properties.
    public static class SyncStamping
    {
        public static void Before(DbContext ctx)
        {
            ctx.ChangeTracker.DetectChanges();
            DateTime now = DateTime.UtcNow;

            foreach (var entry in ctx.ChangeTracker.Entries().ToList())
            {
                if (entry.State != EntityState.Added && entry.State != EntityState.Modified && entry.State != EntityState.Deleted)
                    continue;

                var type = entry.Metadata;
                if (type.FindProperty("SyncId") == null || type.FindProperty("UpdatedAt") == null || type.FindProperty("IsSynced") == null)
                    continue;

                var syncId = entry.Property("SyncId");

                if (entry.State == EntityState.Deleted)
                {
                    string? table = type.GetTableName();
                    if (table == null || syncId.CurrentValue == null) continue;

                    ctx.Set<SyncTombstone>().Add(new SyncTombstone
                    {
                        TableName = table,
                        RowSyncId = (Guid)syncId.CurrentValue,
                        DeletedAt = now
                    });
                    continue;
                }

                if (entry.State == EntityState.Added && (syncId.CurrentValue == null || (Guid)syncId.CurrentValue == Guid.Empty))
                    syncId.CurrentValue = Guid.NewGuid();

                entry.Property("UpdatedAt").CurrentValue = now;
                entry.Property("IsSynced").CurrentValue = false;
            }
        }
    }
}