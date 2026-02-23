using Microsoft.Data.Sqlite;
using scientific_club.Models;

namespace scientific_club.Services
{
    internal class UpdateDataInBase
    {
        public static void Update(object data)
        {
            using var conn = new SqliteConnection($"Data Source={ScientificDb.ConnectionString}");
            conn.Open();

            if (data is ScientificField field)
            {
                using var cmd = new SqliteCommand(
                    "UPDATE ScientificFields SET FieldName = @name WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@name", field.FieldName);
                cmd.Parameters.AddWithValue("@id",   field.Id);
                cmd.ExecuteNonQuery();
            }
            else if (data is Author author)
            {
                if (string.IsNullOrWhiteSpace(author.FullName))
                {
                    MessageBox.Show("ФИО автора не может быть пустым!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var cmd = new SqliteCommand(
                    "UPDATE Authors SET FullName = @name, AcademicRank = @rank, Position = @pos WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@name", author.FullName);
                cmd.Parameters.AddWithValue("@rank", (object?)author.AcademicRank ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@pos",  (object?)author.Position     ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id",   author.Id);
                cmd.ExecuteNonQuery();
            }
            else if (data is Article article)
            {
                if (string.IsNullOrWhiteSpace(article.Title))
                {
                    MessageBox.Show("Название статьи не может быть пустым!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var cmd = new SqliteCommand(
                    "UPDATE Articles SET Title = @title, PublishDate = @date, JournalName = @journal, Rating = @rating WHERE Id = @id",
                    conn);
                cmd.Parameters.AddWithValue("@title",   article.Title);
                cmd.Parameters.AddWithValue("@date",    article.PublishDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@journal", (object?)article.JournalName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@rating",  (object?)article.Rating      ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id",      article.Id);
                cmd.ExecuteNonQuery();
            }

            conn.Close();
        }
    }
}
