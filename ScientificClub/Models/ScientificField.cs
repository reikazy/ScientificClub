using System.ComponentModel;

namespace scientific_club.Models
{
    public class ScientificField
    {
        [Browsable(false)]
        public int Id { get; set; }
        public string FieldName { get; set; } = "";

        public override string ToString() => FieldName;
    }
}
