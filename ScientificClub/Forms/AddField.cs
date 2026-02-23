using scientific_club.Models;
using scientific_club.Services;

namespace scientific_club.Forms
{
    public partial class AddField : Form
    {
        public ScientificField field = new();

        public AddField()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите название области!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            field = new ScientificField { FieldName = textBox1.Text.Trim() };
            AddDataInBase.AddField(field);
            this.Close();
        }
    }
}
