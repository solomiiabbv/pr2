using System.Collections.Generic;
using System.Data.SQLite;
using CalculationJournalApp.Models;

namespace CalculationJournalApp.Services
{
    public class DatabaseService
    {
        private string connectionString = "Data Source=history.db";

        public DatabaseService() { CreateTable(); }

        private void CreateTable()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText =
                        @"CREATE TABLE IF NOT EXISTS History (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Expression TEXT,
                            Result TEXT
                        );";
                    command.ExecuteNonQuery();
                }
            }
        }

        public void SaveResult(string expr, string res)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "INSERT INTO History (Expression, Result) VALUES (@expr, @res)";
                    command.Parameters.AddWithValue("@expr", expr);
                    command.Parameters.AddWithValue("@res", res);
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<CalculationRecord> GetHistory()
        {
            var list = new List<CalculationRecord>();
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT Expression, Result FROM History";
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new CalculationRecord
                            {
                                Expression = reader.GetString(0),
                                Result = reader.GetString(1)
                            });
                        }
                    }
                }
            }
            return list;
        }
    }
}
