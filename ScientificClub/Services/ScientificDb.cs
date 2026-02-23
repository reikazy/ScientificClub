using Microsoft.Data.Sqlite;
using scientific_club.Models;
using System.IO;

namespace scientific_club.Services
{
    internal class ScientificDb
    {
        public static readonly string ConnectionString =
            Path.Combine(AppContext.BaseDirectory, @"..\..\..\ScientificClub.db");

        public static void InitDatabase()
        {
            using var conn = new SqliteConnection($"Data Source={ConnectionString}");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                PRAGMA foreign_keys = ON;

                CREATE TABLE IF NOT EXISTS ScientificFields (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FieldName TEXT NOT NULL UNIQUE
                );

                CREATE TABLE IF NOT EXISTS Authors (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    AcademicRank TEXT,
                    Position TEXT
                );

                CREATE TABLE IF NOT EXISTS Articles (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    PublishDate TEXT NOT NULL,
                    JournalName TEXT,
                    Rating INTEGER CHECK(Rating >= 0 AND Rating <= 100),
                    FieldId INTEGER,
                    FOREIGN KEY (FieldId) REFERENCES ScientificFields(Id)
                );

                CREATE TABLE IF NOT EXISTS ArticleAuthors (
                    ArticleId INTEGER,
                    AuthorId  INTEGER,
                    PRIMARY KEY (ArticleId, AuthorId),
                    FOREIGN KEY (ArticleId) REFERENCES Articles(Id) ON DELETE CASCADE,
                    FOREIGN KEY (AuthorId)  REFERENCES Authors(Id)  ON DELETE CASCADE
                );

                CREATE VIEW IF NOT EXISTS v_AuthorArticles AS
                SELECT
                    a.Id        AS AuthorId,
                    a.FullName  AS AuthorName,
                    a.AcademicRank,
                    ar.Title    AS ArticleTitle,
                    ar.PublishDate,
                    ar.JournalName,
                    ar.Rating
                FROM Authors a
                JOIN ArticleAuthors aa ON a.Id = aa.AuthorId
                JOIN Articles ar       ON aa.ArticleId = ar.Id;

                CREATE VIEW IF NOT EXISTS v_Coauthors AS
                SELECT
                    aa1.AuthorId              AS MainAuthorId,
                    a2.Id                     AS CoauthorId,
                    a2.FullName               AS CoauthorName,
                    a2.AcademicRank,
                    a2.Position,
                    COUNT(*)                  AS SharedCount
                FROM ArticleAuthors aa1
                JOIN ArticleAuthors aa2 ON aa1.ArticleId = aa2.ArticleId AND aa1.AuthorId != aa2.AuthorId
                JOIN Authors a2         ON aa2.AuthorId = a2.Id
                GROUP BY aa1.AuthorId, aa2.AuthorId;
            ";
            cmd.ExecuteNonQuery();
        }

        // ── Fields ──

        public static List<ScientificField> GetFields()
        {
            using var conn = new SqliteConnection($"Data Source={ConnectionString}");
            conn.Open();
            using var cmd = new SqliteCommand(
                "SELECT Id, FieldName FROM ScientificFields ORDER BY FieldName",
                conn);
            using var reader = cmd.ExecuteReader();

            List<ScientificField> list = new();
            while (reader.Read())
            {
                list.Add(new ScientificField
                {
                    Id = reader.GetInt32(0),
                    FieldName = reader.GetString(1)
                });
            }
            return list;
        }

        // ── Authors ──

        public static List<Author> GetAuthors()
        {
            using var conn = new SqliteConnection($"Data Source={ConnectionString}");
            conn.Open();
            using var cmd = new SqliteCommand(
                "SELECT Id, FullName, AcademicRank, Position FROM Authors ORDER BY FullName",
                conn);
            using var reader = cmd.ExecuteReader();

            List<Author> list = new();
            while (reader.Read())
            {
                list.Add(new Author
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    AcademicRank = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Position = reader.IsDBNull(3) ? null : reader.GetString(3)
                });
            }
            return list;
        }

        public static List<Author> GetAuthorsForArticle(int articleId)
        {
            using var conn = new SqliteConnection($"Data Source={ConnectionString}");
            conn.Open();
            using var cmd = new SqliteCommand(
                "SELECT a.Id, a.FullName, a.AcademicRank, a.Position FROM Authors a JOIN ArticleAuthors aa ON a.Id=aa.AuthorId WHERE aa.ArticleId=@id",
                conn);
            cmd.Parameters.AddWithValue("@id", articleId);
            using var reader = cmd.ExecuteReader();

            List<Author> list = new();
            while (reader.Read())
            {
                list.Add(new Author
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    AcademicRank = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Position = reader.IsDBNull(3) ? null : reader.GetString(3)
                });
            }
            return list;
        }

        // ── Articles ──

        public static List<Article> GetArticles()
        {
            using var conn = new SqliteConnection($"Data Source={ConnectionString}");
            conn.Open();
            using var cmd = new SqliteCommand(
                "SELECT ar.Id, ar.Title, ar.PublishDate, ar.JournalName, ar.Rating, ar.FieldId FROM Articles ar ORDER BY ar.PublishDate DESC",
                conn);
            using var reader = cmd.ExecuteReader();

            List<Article> list = new();
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                list.Add(new Article
                {
                    Id = id,
                    Title = reader.GetString(1),
                    PublishDate = DateTime.Parse(reader.GetString(2)),
                    JournalName = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Rating = reader.IsDBNull(4) ? null : (int?)reader.GetInt32(4),
                    Field = reader.IsDBNull(5) ? null : Article.GetField(reader.GetInt32(5)),
                    AuthorsList = Article.GetAuthorsForArticle(id)
                });
            }
            return list;
        }

        // ── Reports ──

        public static List<AuthorArticlesReport> GetAuthorArticlesReport(string authorName, DateTime from, DateTime to)
        {
            using var conn = new SqliteConnection($"Data Source={ConnectionString}");
            conn.Open();
            using var cmd = new SqliteCommand(@"
                SELECT AuthorId, AuthorName, AcademicRank, ArticleTitle, PublishDate, JournalName, Rating
                FROM v_AuthorArticles
                WHERE AuthorName LIKE @name
                  AND PublishDate BETWEEN @from AND @to
                ORDER BY PublishDate DESC", conn);
            cmd.Parameters.AddWithValue("@name", $"%{authorName}%");
            cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));

            List<AuthorArticlesReport> list = new();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new AuthorArticlesReport
                {
                    AuthorId = reader.GetInt32(0),
                    AuthorName = reader.GetString(1),
                    AcademicRank = reader.IsDBNull(2) ? null : reader.GetString(2),
                    ArticleTitle = reader.GetString(3),
                    PublishDate = DateTime.Parse(reader.GetString(4)),
                    JournalName = reader.IsDBNull(5) ? null : reader.GetString(5),
                    Rating = reader.IsDBNull(6) ? null : (int?)reader.GetInt32(6)
                });
            }
            return list;
        }

        public static List<CoauthorReport> GetCoauthorsReport(string authorName, DateTime from, DateTime to)
        {
            using var conn = new SqliteConnection($"Data Source={ConnectionString}");
            conn.Open();
            using var cmd = new SqliteCommand(@"
                SELECT v.CoauthorId, v.CoauthorName, v.AcademicRank, v.Position, SUM(v.SharedCount)
                FROM v_Coauthors v
                JOIN Authors a ON v.MainAuthorId = a.Id
                JOIN ArticleAuthors aa1 ON v.MainAuthorId = aa1.AuthorId
                JOIN Articles ar ON aa1.ArticleId = ar.Id AND ar.PublishDate BETWEEN @from AND @to
                WHERE a.FullName LIKE @name
                GROUP BY v.CoauthorId
                ORDER BY v.CoauthorName", conn);
            cmd.Parameters.AddWithValue("@name", $"%{authorName}%");
            cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));

            List<CoauthorReport> list = new();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CoauthorReport
                {
                    AuthorId = reader.GetInt32(0),
                    AuthorName = reader.GetString(1),
                    AcademicRank = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Position = reader.IsDBNull(3) ? null : reader.GetString(3),
                    SharedCount = reader.GetInt32(4)
                });
            }
            return list;
        }

        public static List<TopArticleReport> GetTopArticlesByField(string fieldName, int topN)
        {
            using var conn = new SqliteConnection($"Data Source={ConnectionString}");
            conn.Open();
            using var cmd = new SqliteCommand(@"
                SELECT ar.Id, ar.Title, ar.Rating, ar.JournalName, ar.PublishDate,
                       GROUP_CONCAT(a.FullName, ', ')
                FROM Articles ar
                JOIN ScientificFields sf ON ar.FieldId = sf.Id AND sf.FieldName LIKE @field
                LEFT JOIN ArticleAuthors aa ON ar.Id = aa.ArticleId
                LEFT JOIN Authors a ON aa.AuthorId = a.Id
                WHERE ar.Rating IS NOT NULL
                GROUP BY ar.Id
                ORDER BY ar.Rating DESC
                LIMIT @top", conn);
            cmd.Parameters.AddWithValue("@field", $"%{fieldName}%");
            cmd.Parameters.AddWithValue("@top", topN);

            List<TopArticleReport> list = new();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new TopArticleReport
                {
                    ArticleId = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Rating = reader.IsDBNull(2) ? null : (int?)reader.GetInt32(2),
                    JournalName = reader.IsDBNull(3) ? null : reader.GetString(3),
                    PublishDate = DateTime.Parse(reader.GetString(4)),
                    Authors = reader.IsDBNull(5) ? "—" : reader.GetString(5)
                });
            }
            return list;
        }

        public static List<FieldJournalCountReport> GetCountByFieldAndJournal(string fieldName, string journalName, DateTime from, DateTime to)
        {
            using var conn = new SqliteConnection($"Data Source={ConnectionString}");
            conn.Open();
            using var cmd = new SqliteCommand(@"
                SELECT sf.FieldName, ar.JournalName, COUNT(*) AS Cnt
                FROM Articles ar
                JOIN ScientificFields sf ON ar.FieldId = sf.Id
                WHERE sf.FieldName LIKE @field
                  AND ar.JournalName LIKE @journal
                  AND ar.PublishDate BETWEEN @from AND @to
                GROUP BY sf.FieldName, ar.JournalName", conn);
            cmd.Parameters.AddWithValue("@field", $"%{fieldName}%");
            cmd.Parameters.AddWithValue("@journal", $"%{journalName}%");
            cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));

            List<FieldJournalCountReport> list = new();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new FieldJournalCountReport
                {
                    FieldName = reader.GetString(0),
                    JournalName = reader.IsDBNull(1) ? "—" : reader.GetString(1),
                    PeriodFrom = from.ToShortDateString(),
                    PeriodTo = to.ToShortDateString(),
                    Count = reader.GetInt32(2)
                });
            }
            return list;
        }
    }
}