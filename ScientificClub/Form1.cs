using scientific_club.Models;
using scientific_club.Services;
using scientific_club.Forms;

namespace scientific_club
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ScientificDb.InitDatabase();
            GetData();
        }

        public void GetData()
        {
            dataGridView1.DataSource = ScientificDb.GetFields();
            dataGridView2.DataSource = ScientificDb.GetAuthors();
            dataGridView3.DataSource = ScientificDb.GetArticles();
        }

        // ── Кнопки добавления ──

        private void buttonAddField_Click(object sender, EventArgs e)
        {
            AddField form = new AddField();
            form.FormClosing += AddField_FormClosing;
            form.ShowDialog();
        }

        private void AddField_FormClosing(object? sender, FormClosingEventArgs e)
        {
            List<ScientificField>? fields = dataGridView1.DataSource as List<ScientificField>;
            if (fields != null && ((AddField)sender!).field.Id > 0)
            {
                fields.Add(((AddField)sender!).field);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = fields;
            }
        }

        private void buttonAddAuthor_Click(object sender, EventArgs e)
        {
            AddAuthor form = new AddAuthor();
            form.FormClosing += AddAuthor_FormClosing;
            form.ShowDialog();
        }

        private void AddAuthor_FormClosing(object? sender, FormClosingEventArgs e)
        {
            List<Author>? authors = dataGridView2.DataSource as List<Author>;
            if (authors != null && ((AddAuthor)sender!).author.Id > 0)
            {
                authors.Add(((AddAuthor)sender!).author);
                dataGridView2.DataSource = null;
                dataGridView2.DataSource = authors;
            }
        }

        private void buttonAddArticle_Click(object sender, EventArgs e)
        {
            AddArticle form = new AddArticle();
            form.FormClosing += AddArticle_FormClosing;
            form.ShowDialog();
        }

        private void AddArticle_FormClosing(object? sender, FormClosingEventArgs e)
        {
            dataGridView3.DataSource = ScientificDb.GetArticles();
        }

        // ── Удаление по Delete ──

        private void DataGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                RowDelete(sender as DataGridView);
                GetData();
            }
        }

        private void RowDelete(DataGridView? dataGrid)
        {
            if (dataGrid?.SelectedCells.Count == 0) return;

            int rowIndex = dataGrid!.SelectedCells[0].RowIndex;
            var data = dataGrid.Rows[rowIndex].DataBoundItem;

            if (data is ScientificField field)
            {
                try 
                {
                    DeleteDataInBase.RemoveField(field.Id);
                    dataGrid.DataSource = ScientificDb.GetFields();
                }
                catch (Exception )
                {
                    MessageBox.Show(
                        "Невозможно удалить научное поле, так как к нему привязаны статьи.",
                        "Ошибка удаления",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                
                
            }
            else if (data is Author author)
            {
                DeleteDataInBase.RemoveAuthor(author.Id);
                dataGrid.DataSource = ScientificDb.GetAuthors();
            }
            else if (data is Article article)
            {
                DeleteDataInBase.RemoveArticle(article.Id);
                dataGrid.DataSource = ScientificDb.GetArticles();
            }
        }

        // ── Редактирование по ячейке ──

        private void CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            var dataGrid = (DataGridView)sender;
            if (dataGrid.SelectedCells.Count == 0) return;

            int rowIndex = dataGrid.SelectedCells[0].RowIndex;
            var data = dataGrid.Rows[rowIndex].DataBoundItem;

            if (data is ScientificField field)
            {
                try
                {
                    DeleteDataInBase.RemoveField(field.Id);  
                }
                catch (Exception)
                {
                    MessageBox.Show(
                        "Невозможно удалить научное поле, так как к нему привязаны статьи.",
                        "Ошибка удаления",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                dataGrid.DataSource = ScientificDb.GetFields();
            }
            else if (data is Author author)
            {
                UpdateDataInBase.Update(author);
                GetData();
            }
            else if (data is Article article)
            {
                UpdateDataInBase.Update(article);
                GetData();
            }
        }

        // ── Интерактивные запросы ──

        // Запрос 1: Статьи автора за период
        private void buttonQuery1_Click(object sender, EventArgs e)
        {
            dataGridView4.DataSource = ScientificDb.GetAuthorArticlesReport(
                textBoxAuthor.Text,
                dateTimePickerFrom.Value.Date,
                dateTimePickerTo.Value.Date);
        }

        // Запрос 2: Соавторы автора за период
        private void buttonQuery2_Click(object sender, EventArgs e)
        {
            dataGridView4.DataSource = ScientificDb.GetCoauthorsReport(
                textBoxAuthor.Text,
                dateTimePickerFrom.Value.Date,
                dateTimePickerTo.Value.Date);
        }

        // Запрос 3: Топ-N статей по области
        private void buttonQuery3_Click(object sender, EventArgs e)
        {
            dataGridView4.DataSource = ScientificDb.GetTopArticlesByField(
                textBoxField.Text,
                (int)numericUpDownTop.Value);
        }

        // Запрос 4: Кол-во статей по области/журналу/периоду
        private void buttonQuery4_Click(object sender, EventArgs e)
        {
            dataGridView4.DataSource = ScientificDb.GetCountByFieldAndJournal(
                textBoxField.Text,
                textBoxJournal.Text,
                dateTimePickerFrom.Value.Date,
                dateTimePickerTo.Value.Date);
        }
    }
}
