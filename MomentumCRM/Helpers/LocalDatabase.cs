using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace MomentumCRM.Helpers
{
    public static class LocalDatabase
    {
        private static readonly string _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "local_momentum.db");

        public static void Initialize()
        {
            if (!File.Exists(_dbPath))
            {
                using (var connection = new SqliteConnection($"Data Source={_dbPath}"))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = @"
                        CREATE TABLE SyncQueue (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            HttpMethod TEXT,
                            Url TEXT,
                            BodyJson TEXT,
                            IsSynced INTEGER DEFAULT 0,
                            ErrorMessage TEXT
                        );";
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void EnqueueTransaction(string method, string url, string bodyJson)
        {
            using (var connection = new SqliteConnection($"Data Source={_dbPath}"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO SyncQueue (HttpMethod, Url, BodyJson, IsSynced) VALUES (@method, @url, @body, 0)";
                command.Parameters.AddWithValue("@method", method);
                command.Parameters.AddWithValue("@url", url);
                command.Parameters.AddWithValue("@body", bodyJson ?? "");
                command.ExecuteNonQuery();
            }
        }
    }
}