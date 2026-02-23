using scientific_club.Models;
using scientific_club.Services;

namespace scientific_club.Forms
{
    public partial class AddArticle : Form
    {
        public Article article = new();

        public AddArticle()
        {
            InitializeComponent();

            comboBox1.Items.Add("— не выбрана —");
            comboBox1.Items.AddRange(ScientificDb.GetFields().ToArray());
            comboBox1.SelectedIndex = 0;

            checkedListBox1.Items.AddRange(ScientificDb.GetAuthors().ToArray());

            dateTimePicker1.Value = DateTime.Now;
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите название статьи!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (checkedListBox1.CheckedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одного автора!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedField = comboBox1.SelectedItem as ScientificField;

            article = new Article
            {
                Title       = textBox1.Text.Trim(),
                PublishDate = dateTimePicker1.Value.Date,
                JournalName = string.IsNullOrWhiteSpace(textBox2.Text) ? null : textBox2.Text.Trim(),
                Rating      = (int?)numericUpDown1.Value,
                Field       = selectedField,
            };

            var authorIds = new List<int>();
            foreach (var item in checkedListBox1.CheckedItems)
            {
                
                if (item is Author author)
                {
                    authorIds.Add(author.Id);
                }
            }
            AddDataInBase.AddArticle(article, authorIds);
            this.Close();
        }

        
    }
}
