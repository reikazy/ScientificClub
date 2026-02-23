using System.ComponentModel;

namespace scientific_club.Models
{
    public class Author
    {
        [Browsable(false)]
        public int Id { get; set; }

        [DisplayName("ФИО")]
        public string FullName { get; set; } = "";

        [DisplayName("Учёное звание")]
        public string? AcademicRank { get; set; }

        [DisplayName("Должность")]
        public string? Position { get; set; }

        public override string ToString() => FullName;
    }
}
