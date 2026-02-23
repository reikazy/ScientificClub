using Microsoft.Data.Sqlite;
using scientific_club.Models;

namespace scientific_club.Services
{
    public class AddDataInBase
    {
        public static ScientificField AddField(ScientificField field)
        {
            using var conn = new SqliteConnection($"Data Source={ScientificDb.ConnectionString}");
            conn.Open();

            using var cmd = new SqliteCommand(
                "INSERT INTO ScientificFields (FieldName) VALUES (@name)", conn);
            cmd.Parameters.AddWithValue("@name", field.FieldName);
            cmd.ExecuteNonQuery();

            field.Id = GetLastId(conn);
            return field;
        }

        public static Author AddAuthor(Author author)
        {
            using var conn = new SqliteConnection($"Data Source={ScientificDb.ConnectionString}");
            conn.Open();

            using var cmd = new SqliteCommand(
                "INSERT INTO Authors (FullName, AcademicRank, Position) VALUES (@name, @rank, @pos)", conn);
            cmd.Parameters.AddWithValue("@name", author.FullName);
            cmd.Parameters.AddWithValue("@rank", (object?)author.AcademicRank ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@pos",  (object?)author.Position     ?? DBNull.Value);
            cmd.ExecuteNonQuery();

            author.Id = GetLastId(conn);
            return author;
        }

        public static Article AddArticle(Article article, List<int> authorIds)
        {
            using var conn = new SqliteConnection($"Data Source={ScientificDb.ConnectionString}");
            conn.Open();

            using var cmd = new SqliteCommand(
                "INSERT INTO Articles (Title, PublishDate, JournalName, Rating, FieldId) VALUES (@title, @date, @journal, @rating, @field)",
                conn);
            cmd.Parameters.AddWithValue("@title",   article.Title);
            cmd.Parameters.AddWithValue("@date",    article.PublishDate.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@journal", (object?)article.JournalName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@rating",  (object?)article.Rating      ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@field",   (object?)article.Field?.Id   ?? DBNull.Value);
            cmd.ExecuteNonQuery();

            article.Id = GetLastId(conn);

            foreach (int authorId in authorIds)
            {
                using var link = new SqliteCommand(
                    "INSERT OR IGNORE INTO ArticleAuthors (ArticleId, AuthorId) VALUES (@a, @b)", conn);
                link.Parameters.AddWithValue("@a", article.Id);
                link.Parameters.AddWithValue("@b", authorId);
                link.ExecuteNonQuery();
            }

            return article;
        }

        private static int GetLastId(SqliteConnection conn)
        {
            using var cmd = new SqliteCommand("SELECT last_insert_rowid();", conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
