using System.ComponentModel;

namespace scientific_club.Models
{
    public class AuthorArticlesReport
    {
        [Browsable(false)]
        public int AuthorId { get; set; }

        [DisplayName("ФИО автора")]
        public string AuthorName { get; set; } = "";

        [DisplayName("Звание")]
        public string? AcademicRank { get; set; }

        [DisplayName("Название статьи")]
        public string ArticleTitle { get; set; } = "";

        [DisplayName("Дата публикации")]
        public DateTime PublishDate { get; set; }

        [DisplayName("Журнал")]
        public string? JournalName { get; set; }

        [DisplayName("Рейтинг")]
        public int? Rating { get; set; }
    }

    public class CoauthorReport
    {
        [Browsable(false)]
        public int AuthorId { get; set; }

        [DisplayName("ФИО соавтора")]
        public string AuthorName { get; set; } = "";

        [DisplayName("Звание")]
        public string? AcademicRank { get; set; }

        [DisplayName("Должность")]
        public string? Position { get; set; }

        [DisplayName("Совместных статей")]
        public int SharedCount { get; set; }
    }

    public class TopArticleReport
    {
        [Browsable(false)]
        public int ArticleId { get; set; }

        [DisplayName("Название")]
        public string Title { get; set; } = "";

        [DisplayName("Рейтинг")]
        public int? Rating { get; set; }

        [DisplayName("Журнал")]
        public string? JournalName { get; set; }

        [DisplayName("Дата")]
        public DateTime PublishDate { get; set; }

        [DisplayName("Авторы")]
        public string Authors { get; set; } = "";
    }

    public class FieldJournalCountReport
    {
        [DisplayName("Научная область")]
        public string FieldName { get; set; } = "";

        [DisplayName("Журнал")]
        public string JournalName { get; set; } = "";

        [Browsable(false)]
        public string PeriodFrom { get; set; } = "";

        [Browsable(false)]
        public string PeriodTo { get; set; } = "";

        [DisplayName("Количество статей")]
        public int Count { get; set; }
    }
}
