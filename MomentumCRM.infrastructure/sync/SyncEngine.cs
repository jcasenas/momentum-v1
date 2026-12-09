using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace MomentumCRM.infrastructure.sync
{
    public class SyncReport
    {
        public string Name = "";
        public int Pushed;      // local -> cloud
        public int Pulled;      // cloud -> local
        public int Deleted;
        public int Skipped;     // rows that could not be applied this time (retried on the next run)
        public List<string> Errors = new List<string>();
    }

    // Two-way sync of two databases that share one EF model (local and cloud).
    //
    // How it works
    //  * Every synced row has SyncId (the same on both sides; the int ids differ), UpdatedAt (UTC) and IsSynced.
    //    IsSynced = false means "changed on this side and not sent yet".
    //  * Foreign keys are translated through SyncId: the parent is found in the source by its id, then in the
    //    target by its SyncId, so int ids may differ between databases.
    //  * Conflict (the same row changed on both sides): the newest UpdatedAt wins.
    //  * Deletes travel as tombstones. A delete beats an older edit; an edit newer than the delete brings the row back.
    //  * The cloud is pulled before the local side is pushed, so rows both sides created independently (seeded plans,
    //    the superadmin login...) are matched by a natural key and take the cloud values on the first sync.
    //  * Raw SQL on purpose: it works the same for normal and shadow properties and never fires the stamping in SaveChanges.
    public static class SyncEngine
    {
        private class Fk
        {
            public string Column = "";
            public Table Principal = null!;
        }

        private class Table
        {
            public string Plain = "";                 // table name
            public string Full = "";                  // [schema].[table]
            public List<string> Cols = new List<string>();
            public string Pk = "";
            public bool PkIdentity;
            public List<Fk> Fks = new List<Fk>();
            public string[]? Natural;                 // columns that identify the "same" row on both sides
        }

        // naturalKeys: table name -> columns, e.g. "SubscriptionPlans" -> { "Name" }
        public static SyncReport Run(DbContext local, DbContext cloud, string name, IDictionary<string, string[]> naturalKeys)
        {
            var report = new SyncReport { Name = name };
            var tables = Describe(local, naturalKeys);

            local.Database.OpenConnection();
            cloud.Database.OpenConnection();
            try
            {
                DbConnection a = local.Database.GetDbConnection();
                DbConnection b = cloud.Database.GetDbConnection();

                // deletes first, so a deleted row is never copied back by mistake
                ApplyTombstones(a, b, tables, report, true);
                ApplyTombstones(b, a, tables, report, false);

                // parents before children; cloud first, then local
                foreach (Table t in tables)
                {
                    Transfer(b, a, t, report, false);
                    Transfer(a, b, t, report, true);
                }

                string cleanup = "DELETE FROM [dbo].[SyncTombstones] WHERE [IsSynced] = 1 AND [DeletedAt] < DATEADD(day, -30, SYSUTCDATETIME())";
                Exec(a, cleanup);
                Exec(b, cleanup);
            }
            finally
            {
                local.Database.CloseConnection();
                cloud.Database.CloseConnection();
            }
            return report;
        }

        // Rows on this side that were not sent yet (changes and deletes)
        public static int CountPending(DbContext ctx)
        {
            var tables = Describe(ctx, new Dictionary<string, string[]>());
            ctx.Database.OpenConnection();
            try
            {
                DbConnection c = ctx.Database.GetDbConnection();
                int total = 0;
                foreach (Table t in tables)
                    total += Convert.ToInt32(Scalar(c, "SELECT COUNT(*) FROM " + t.Full + " WHERE [IsSynced] = 0") ?? 0);
                total += Convert.ToInt32(Scalar(c, "SELECT COUNT(*) FROM [dbo].[SyncTombstones] WHERE [IsSynced] = 0") ?? 0);
                return total;
            }
            finally
            {
                ctx.Database.CloseConnection();
            }
        }

        // ---------- model ----------
        private static List<Table> Describe(DbContext ctx, IDictionary<string, string[]> naturalKeys)
        {
            var byName = new Dictionary<string, Table>();
            var types = new Dictionary<string, IEntityType>();

            foreach (IEntityType type in ctx.Model.GetEntityTypes())
            {
                string? name = type.GetTableName();
                if (name == null || type.IsOwned() || byName.ContainsKey(name)) continue;
                if (type.FindProperty("SyncId") == null || type.FindProperty("UpdatedAt") == null || type.FindProperty("IsSynced") == null) continue;

                IKey? key = type.FindPrimaryKey();
                if (key == null || key.Properties.Count != 1) continue;

                string? schema = type.GetSchema();
                var store = StoreObjectIdentifier.Table(name, schema);
                var table = new Table { Plain = name, Full = "[" + (schema ?? "dbo") + "].[" + name + "]" };

                foreach (IProperty p in type.GetProperties())
                {
                    string? column = p.GetColumnName(store);
                    if (column != null) table.Cols.Add(column);
                }

                IProperty pk = key.Properties[0];
                table.Pk = pk.GetColumnName(store)!;
                table.PkIdentity = pk.ValueGenerated == ValueGenerated.OnAdd && (pk.ClrType == typeof(int) || pk.ClrType == typeof(long));
                if (naturalKeys.TryGetValue(name, out string[]? natural)) table.Natural = natural;

                byName[name] = table;
                types[name] = type;
            }

            foreach (var pair in types)
            {
                Table table = byName[pair.Key];
                var store = StoreObjectIdentifier.Table(pair.Key, pair.Value.GetSchema());

                foreach (IForeignKey fk in pair.Value.GetForeignKeys())
                {
                    if (fk.Properties.Count != 1) continue;
                    string? principalName = fk.PrincipalEntityType.GetTableName();
                    if (principalName == null || principalName == pair.Key || !byName.ContainsKey(principalName)) continue;

                    Table principal = byName[principalName];
                    // only keys that point at the primary key can be translated
                    string? principalColumn = fk.PrincipalKey.Properties[0].GetColumnName(
                        StoreObjectIdentifier.Table(principalName, fk.PrincipalEntityType.GetSchema()));
                    if (principalColumn != principal.Pk) continue;

                    string? column = fk.Properties[0].GetColumnName(store);
                    if (column == null) continue;
                    table.Fks.Add(new Fk { Column = column, Principal = principal });
                }
            }

            // parents first
            var sorted = new List<Table>();
            var seen = new HashSet<Table>();
            void Visit(Table t)
            {
                if (!seen.Add(t)) return;
                foreach (Fk fk in t.Fks) Visit(fk.Principal);
                sorted.Add(t);
            }
            foreach (Table t in byName.Values) Visit(t);
            return sorted;
        }

        // ---------- copying rows ----------
        private static void Transfer(DbConnection src, DbConnection dst, Table t, SyncReport report, bool push)
        {
            string columns = string.Join(", ", t.Cols.Select(c => "[" + c + "]"));
            var rows = Read(src, "SELECT " + columns + " FROM " + t.Full + " WHERE [IsSynced] = 0");

            foreach (var row in rows)
            {
                try
                {
                    if (Apply(src, dst, t, row))
                    {
                        if (push) report.Pushed++; else report.Pulled++;
                    }
                }
                catch (Exception ex)
                {
                    report.Skipped++;
                    report.Errors.Add(t.Plain + ": " + ex.Message);
                }
            }
        }

        // true = the row was copied
        private static bool Apply(DbConnection src, DbConnection dst, Table t, Dictionary<string, object?> row)
        {
            object syncId = row["SyncId"]!;
            DateTime updated = (DateTime)row["UpdatedAt"]!;

            // deleted on the other side after this change: the delete wins and will reach this side
            object? deletedAt = Scalar(dst, "SELECT MAX([DeletedAt]) FROM [dbo].[SyncTombstones] WHERE [TableName] = @t AND [RowSyncId] = @s",
                ("@t", t.Plain), ("@s", syncId));
            if (deletedAt is DateTime deleted)
            {
                if (deleted >= updated) return false;
                Exec(dst, "DELETE FROM [dbo].[SyncTombstones] WHERE [TableName] = @t AND [RowSyncId] = @s", ("@t", t.Plain), ("@s", syncId));
            }

            // the same row on the other side
            var existing = Read(dst, "SELECT [" + t.Pk + "], [UpdatedAt], [IsSynced] FROM " + t.Full + " WHERE [SyncId] = @s", ("@s", syncId));
            bool adopt = false;

            if (existing.Count == 0 && t.Natural != null)
            {
                string where = string.Join(" AND ", t.Natural.Select((c, i) => "[" + c + "] = @n" + i));
                var args = t.Natural.Select((c, i) => ("@n" + i, row[c])).ToArray();
                existing = Read(dst, "SELECT [" + t.Pk + "], [UpdatedAt], [IsSynced] FROM " + t.Full + " WHERE " + where, args);
                adopt = existing.Count > 0;
            }

            if (existing.Count > 0)
            {
                bool pending = !(bool)existing[0]["IsSynced"]!;
                DateTime theirs = (DateTime)existing[0]["UpdatedAt"]!;

                // changed on both sides: the newest edit wins
                if (!adopt && pending)
                {
                    if (theirs > updated) return false;           // theirs is newer; it is copied the other way
                    if (theirs == updated)
                    {
                        MarkSynced(src, t, row);
                        Exec(dst, "UPDATE " + t.Full + " SET [IsSynced] = 1 WHERE [" + t.Pk + "] = @k", ("@k", existing[0][t.Pk]));
                        return false;
                    }
                }

                var sets = new List<string>();
                var values = new List<(string, object?)>();
                int i = 0;
                foreach (string column in t.Cols)
                {
                    if (column == t.Pk) continue;
                    if (column == "SyncId" && !adopt) continue;
                    if (column == "IsSynced") continue;
                    string p = "@p" + i++;
                    sets.Add("[" + column + "] = " + p);
                    values.Add((p, Value(src, dst, t, column, row[column])));
                }
                sets.Add("[IsSynced] = 1");
                values.Add(("@key", existing[0][t.Pk]));

                Exec(dst, "UPDATE " + t.Full + " SET " + string.Join(", ", sets) + " WHERE [" + t.Pk + "] = @key", values.ToArray());
            }
            else
            {
                var names = new List<string>();
                var marks = new List<string>();
                var values = new List<(string, object?)>();
                int i = 0;
                foreach (string column in t.Cols)
                {
                    if (column == t.Pk && t.PkIdentity) continue;
                    if (column == "IsSynced") continue;
                    string p = "@p" + i++;
                    names.Add("[" + column + "]");
                    marks.Add(p);
                    values.Add((p, Value(src, dst, t, column, row[column])));
                }
                names.Add("[IsSynced]");
                marks.Add("1");
                Exec(dst, "INSERT INTO " + t.Full + " (" + string.Join(", ", names) + ") VALUES (" + string.Join(", ", marks) + ")", values.ToArray());
            }

            MarkSynced(src, t, row);
            return true;
        }

        // A foreign key points at a row of another table: find the same parent on the other side
        private static object? Value(DbConnection src, DbConnection dst, Table t, string column, object? value)
        {
            if (value == null) return null;
            Fk? fk = t.Fks.FirstOrDefault(f => f.Column == column);
            if (fk == null) return value;

            object? parent = Scalar(src, "SELECT [SyncId] FROM " + fk.Principal.Full + " WHERE [" + fk.Principal.Pk + "] = @v", ("@v", value));
            if (parent == null) throw new InvalidOperationException("the " + fk.Principal.Plain + " it belongs to was not found");

            object? key = Scalar(dst, "SELECT [" + fk.Principal.Pk + "] FROM " + fk.Principal.Full + " WHERE [SyncId] = @s", ("@s", parent));
            if (key == null) throw new InvalidOperationException("the " + fk.Principal.Plain + " it belongs to is not synced yet");
            return key;
        }

        // Only if the row was not changed again while it was being copied
        private static void MarkSynced(DbConnection src, Table t, Dictionary<string, object?> row)
        {
            Exec(src, "UPDATE " + t.Full + " SET [IsSynced] = 1 WHERE [" + t.Pk + "] = @k AND [UpdatedAt] = @u",
                ("@k", row[t.Pk]), ("@u", row["UpdatedAt"]));
        }

        // ---------- deletes ----------
        private static void ApplyTombstones(DbConnection src, DbConnection dst, List<Table> tables, SyncReport report, bool push)
        {
            var tombstones = Read(src, "SELECT [TombstoneId], [TableName], [RowSyncId], [DeletedAt] FROM [dbo].[SyncTombstones] WHERE [IsSynced] = 0");

            // children before parents
            foreach (var tomb in tombstones.OrderByDescending(x => tables.FindIndex(t => t.Plain == (string)x["TableName"]!)))
            {
                string tableName = (string)tomb["TableName"]!;
                Table? t = tables.FirstOrDefault(x => x.Plain == tableName);
                bool done = true;

                if (t != null)
                {
                    var rows = Read(dst, "SELECT [" + t.Pk + "], [UpdatedAt] FROM " + t.Full + " WHERE [SyncId] = @s", ("@s", tomb["RowSyncId"]));
                    if (rows.Count > 0 && (DateTime)rows[0]["UpdatedAt"]! <= (DateTime)tomb["DeletedAt"]!)
                    {
                        try
                        {
                            Exec(dst, "DELETE FROM " + t.Full + " WHERE [" + t.Pk + "] = @k", ("@k", rows[0][t.Pk]));
                            report.Deleted++;
                        }
                        catch (Exception ex)
                        {
                            // still used by something on that side: try again next time
                            done = false;
                            report.Errors.Add(tableName + " (delete): " + ex.Message);
                        }
                    }
                }

                if (done) Exec(src, "UPDATE [dbo].[SyncTombstones] SET [IsSynced] = 1 WHERE [TombstoneId] = @id", ("@id", tomb["TombstoneId"]));
            }
        }

        // ---------- small ADO helpers ----------
        private static DbCommand Command(DbConnection c, string sql, (string, object?)[] args)
        {
            DbCommand cmd = c.CreateCommand();
            cmd.CommandText = sql;
            cmd.CommandTimeout = 60;
            foreach (var (name, value) in args)
            {
                DbParameter p = cmd.CreateParameter();
                p.ParameterName = name;
                p.Value = value ?? DBNull.Value;
                // A plain DateTime parameter would be sent as datetime (rounded to 3 ms) and never match a datetime2 column
                if (value is DateTime) p.DbType = DbType.DateTime2;
                cmd.Parameters.Add(p);
            }
            return cmd;
        }

        private static List<Dictionary<string, object?>> Read(DbConnection c, string sql, params (string, object?)[] args)
        {
            var list = new List<Dictionary<string, object?>>();
            using (DbCommand cmd = Command(c, sql, args))
            using (DbDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var row = new Dictionary<string, object?>();
                    for (int i = 0; i < reader.FieldCount; i++)
                        row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                    list.Add(row);
                }
            }
            return list;
        }

        private static object? Scalar(DbConnection c, string sql, params (string, object?)[] args)
        {
            using (DbCommand cmd = Command(c, sql, args))
            {
                object? result = cmd.ExecuteScalar();
                return result == null || result == DBNull.Value ? null : result;
            }
        }

        private static int Exec(DbConnection c, string sql, params (string, object?)[] args)
        {
            using (DbCommand cmd = Command(c, sql, args))
                return cmd.ExecuteNonQuery();
        }
    }
}