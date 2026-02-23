using scientific_club.Services;
using System.ComponentModel;

namespace scientific_club.Models
{
    public class Article
    {
        [Browsable(false)]
        public int Id { get; set; }

        [DisplayName("Название")]
        public string Title { get; set; } = "";

        [DisplayName("Дата публикации")]
        public DateTime PublishDate { get; set; }

        [DisplayName("Журнал")]
        public string? JournalName { get; set; }

        [DisplayName("Рейтинг")]
        public int? Rating { get; set; }

        [Browsable(false)]
        public ScientificField? Field { get; set; }

        [Browsable(false)]
        public int DisplayFieldId => Field?.Id ?? 0;

        [DisplayName("Научная область")]
        public string DisplayFieldName => Field?.FieldName ?? "—";

        [DisplayName("Авторы")]
        public string DisplayAuthors => string.Join(", ", AuthorsList.Select(a => a.FullName));

        [Browsable(false)]
        public List<Author> AuthorsList { get; set; } = new();

        public static ScientificField? GetField(int id)
        {
            return ScientificDb.GetFields().Find(f => f.Id == id);
        }

        public static List<Author> GetAuthorsForArticle(int articleId)
        {
            return ScientificDb.GetAuthorsForArticle(articleId);
        }
    }
}
