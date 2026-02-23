using Microsoft.Data.Sqlite;
using scientific_club.Services;

namespace scientific_club.Services
{
    internal class DeleteDataInBase
    {
        public static void RemoveField(int id)
        {
            using var conn = new SqliteConnection($"Data Source={ScientificDb.ConnectionString}");
            conn.Open();
            using var cmd = new SqliteCommand($"DELETE FROM ScientificFields WHERE Id = {id}", conn);
            cmd.ExecuteNonQuery();
        }

        public static void RemoveAuthor(int id)
        {
            using var conn = new SqliteConnection($"Data Source={ScientificDb.ConnectionString}");
            conn.Open();
            using var cmd = new SqliteCommand($"DELETE FROM Authors WHERE Id = {id}", conn);
            cmd.ExecuteNonQuery();
        }

        public static void RemoveArticle(int id)
        {
            using var conn = new SqliteConnection($"Data Source={ScientificDb.ConnectionString}");
            conn.Open();
            using var cmd = new SqliteCommand($"DELETE FROM Articles WHERE Id = {id}", conn);
            cmd.ExecuteNonQuery();
        }
    }
}
