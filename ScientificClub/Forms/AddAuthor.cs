using scientific_club.Models;
using scientific_club.Services;

namespace scientific_club.Forms
{
    public partial class AddAuthor : Form
    {
        public Author author = new();

        public AddAuthor()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите ФИО автора!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            author = new Author
            {
                FullName     = textBox1.Text.Trim(),
                AcademicRank = comboBox1.SelectedIndex > 0 ? comboBox1.SelectedItem?.ToString() : null,
                Position     = comboBox2.SelectedIndex > 0 ? comboBox2.SelectedItem?.ToString() : null,
            };

            AddDataInBase.AddAuthor(author);
            this.Close();
        }
    }
}
