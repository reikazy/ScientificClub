namespace scientific_club
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPageData = new TabPage();
            labelFields = new Label();
            buttonAddField = new Button();
            dataGridView1 = new DataGridView();
            labelAuthors = new Label();
            buttonAddAuthor = new Button();
            dataGridView2 = new DataGridView();
            labelArticles = new Label();
            buttonAddArticle = new Button();
            dataGridView3 = new DataGridView();
            tabPageQueries = new TabPage();
            panelParams = new Panel();
            labelAuthorQ = new Label();
            textBoxAuthor = new TextBox();
            labelFromQ = new Label();
            dateTimePickerFrom = new DateTimePicker();
            labelToQ = new Label();
            dateTimePickerTo = new DateTimePicker();
            labelFieldQ = new Label();
            textBoxField = new TextBox();
            labelJournalQ = new Label();
            textBoxJournal = new TextBox();
            labelTopN = new Label();
            numericUpDownTop = new NumericUpDown();
            buttonQuery1 = new Button();
            buttonQuery2 = new Button();
            buttonQuery3 = new Button();
            buttonQuery4 = new Button();
            dataGridView4 = new DataGridView();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            tabControl1.SuspendLayout();
            tabPageData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            tabPageQueries.SuspendLayout();
            panelParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTop).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView4).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPageData);
            tabControl1.Controls.Add(tabPageQueries);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(860, 660);
            tabControl1.TabIndex = 0;
            // 
            // tabPageData
            // 
            tabPageData.Controls.Add(labelFields);
            tabPageData.Controls.Add(buttonAddField);
            tabPageData.Controls.Add(dataGridView1);
            tabPageData.Controls.Add(labelAuthors);
            tabPageData.Controls.Add(buttonAddAuthor);
            tabPageData.Controls.Add(dataGridView2);
            tabPageData.Controls.Add(labelArticles);
            tabPageData.Controls.Add(buttonAddArticle);
            tabPageData.Controls.Add(dataGridView3);
            tabPageData.Location = new Point(4, 24);
            tabPageData.Name = "tabPageData";
            tabPageData.Padding = new Padding(4);
            tabPageData.Size = new Size(852, 632);
            tabPageData.TabIndex = 0;
            tabPageData.Text = "Данные";
            // 
            // labelFields
            // 
            labelFields.AutoSize = true;
            labelFields.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelFields.Location = new Point(6, 6);
            labelFields.Name = "labelFields";
            labelFields.Size = new Size(108, 15);
            labelFields.TabIndex = 0;
            labelFields.Text = "Научные области";
            // 
            // buttonAddField
            // 
            buttonAddField.Location = new Point(6, 26);
            buttonAddField.Name = "buttonAddField";
            buttonAddField.Size = new Size(150, 26);
            buttonAddField.TabIndex = 1;
            buttonAddField.Text = "+ Добавить область";
            buttonAddField.Click += buttonAddField_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Location = new Point(6, 56);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(360, 180);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellValueChanged += CellValueChanged;
            dataGridView1.KeyDown += DataGrid_KeyDown;
            // 
            // labelAuthors
            // 
            labelAuthors.AutoSize = true;
            labelAuthors.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelAuthors.Location = new Point(380, 6);
            labelAuthors.Name = "labelAuthors";
            labelAuthors.Size = new Size(51, 15);
            labelAuthors.TabIndex = 3;
            labelAuthors.Text = "Авторы";
            // 
            // buttonAddAuthor
            // 
            buttonAddAuthor.Location = new Point(380, 26);
            buttonAddAuthor.Name = "buttonAddAuthor";
            buttonAddAuthor.Size = new Size(150, 26);
            buttonAddAuthor.TabIndex = 4;
            buttonAddAuthor.Text = "+ Добавить автора";
            buttonAddAuthor.Click += buttonAddAuthor_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.Location = new Point(380, 56);
            dataGridView2.MultiSelect = false;
            dataGridView2.Name = "dataGridView2";
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.Size = new Size(440, 180);
            dataGridView2.TabIndex = 5;
            dataGridView2.CellValueChanged += CellValueChanged;
            dataGridView2.KeyDown += DataGrid_KeyDown;
            // 
            // labelArticles
            // 
            labelArticles.AutoSize = true;
            labelArticles.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelArticles.Location = new Point(6, 250);
            labelArticles.Name = "labelArticles";
            labelArticles.Size = new Size(45, 15);
            labelArticles.TabIndex = 6;
            labelArticles.Text = "Статьи";
            // 
            // buttonAddArticle
            // 
            buttonAddArticle.Location = new Point(6, 270);
            buttonAddArticle.Name = "buttonAddArticle";
            buttonAddArticle.Size = new Size(155, 26);
            buttonAddArticle.TabIndex = 7;
            buttonAddArticle.Text = "+ Добавить статью";
            buttonAddArticle.Click += buttonAddArticle_Click;
            // 
            // dataGridView3
            // 
            dataGridView3.AllowUserToAddRows = false;
            dataGridView3.AllowUserToDeleteRows = false;
            dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView3.Location = new Point(6, 302);
            dataGridView3.MultiSelect = false;
            dataGridView3.Name = "dataGridView3";
            dataGridView3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView3.Size = new Size(814, 300);
            dataGridView3.TabIndex = 8;
            dataGridView3.CellValueChanged += CellValueChanged;
            dataGridView3.KeyDown += DataGrid_KeyDown;
            // 
            // tabPageQueries
            // 
            tabPageQueries.Controls.Add(panelParams);
            tabPageQueries.Controls.Add(dataGridView4);
            tabPageQueries.Location = new Point(4, 24);
            tabPageQueries.Name = "tabPageQueries";
            tabPageQueries.Padding = new Padding(4);
            tabPageQueries.Size = new Size(852, 632);
            tabPageQueries.TabIndex = 1;
            tabPageQueries.Text = "Запросы";
            // 
            // panelParams
            // 
            panelParams.Controls.Add(labelAuthorQ);
            panelParams.Controls.Add(textBoxAuthor);
            panelParams.Controls.Add(labelFromQ);
            panelParams.Controls.Add(dateTimePickerFrom);
            panelParams.Controls.Add(labelToQ);
            panelParams.Controls.Add(dateTimePickerTo);
            panelParams.Controls.Add(labelFieldQ);
            panelParams.Controls.Add(textBoxField);
            panelParams.Controls.Add(labelJournalQ);
            panelParams.Controls.Add(textBoxJournal);
            panelParams.Controls.Add(labelTopN);
            panelParams.Controls.Add(numericUpDownTop);
            panelParams.Controls.Add(buttonQuery1);
            panelParams.Controls.Add(buttonQuery2);
            panelParams.Controls.Add(buttonQuery3);
            panelParams.Controls.Add(buttonQuery4);
            panelParams.Location = new Point(0, 0);
            panelParams.Name = "panelParams";
            panelParams.Size = new Size(852, 129);
            panelParams.TabIndex = 0;
            // 
            // labelAuthorQ
            // 
            labelAuthorQ.AutoSize = true;
            labelAuthorQ.Location = new Point(6, 10);
            labelAuthorQ.Name = "labelAuthorQ";
            labelAuthorQ.Size = new Size(43, 15);
            labelAuthorQ.TabIndex = 0;
            labelAuthorQ.Text = "Автор:";
            // 
            // textBoxAuthor
            // 
            textBoxAuthor.Location = new Point(55, 8);
            textBoxAuthor.Name = "textBoxAuthor";
            textBoxAuthor.Size = new Size(200, 23);
            textBoxAuthor.TabIndex = 1;
            // 
            // labelFromQ
            // 
            labelFromQ.AutoSize = true;
            labelFromQ.Location = new Point(270, 10);
            labelFromQ.Name = "labelFromQ";
            labelFromQ.Size = new Size(18, 15);
            labelFromQ.TabIndex = 2;
            labelFromQ.Text = "С:";
            // 
            // dateTimePickerFrom
            // 
            dateTimePickerFrom.Format = DateTimePickerFormat.Short;
            dateTimePickerFrom.Location = new Point(290, 6);
            dateTimePickerFrom.Name = "dateTimePickerFrom";
            dateTimePickerFrom.Size = new Size(140, 23);
            dateTimePickerFrom.TabIndex = 3;
            dateTimePickerFrom.Value = new DateTime(2024, 2, 23, 0, 0, 0, 0);
            // 
            // labelToQ
            // 
            labelToQ.AutoSize = true;
            labelToQ.Location = new Point(440, 10);
            labelToQ.Name = "labelToQ";
            labelToQ.Size = new Size(26, 15);
            labelToQ.TabIndex = 4;
            labelToQ.Text = "По:";
            // 
            // dateTimePickerTo
            // 
            dateTimePickerTo.Format = DateTimePickerFormat.Short;
            dateTimePickerTo.Location = new Point(472, 5);
            dateTimePickerTo.Name = "dateTimePickerTo";
            dateTimePickerTo.Size = new Size(140, 23);
            dateTimePickerTo.TabIndex = 5;
            // 
            // labelFieldQ
            // 
            labelFieldQ.AutoSize = true;
            labelFieldQ.Location = new Point(6, 44);
            labelFieldQ.Name = "labelFieldQ";
            labelFieldQ.Size = new Size(56, 15);
            labelFieldQ.TabIndex = 6;
            labelFieldQ.Text = "Область:";
            // 
            // textBoxField
            // 
            textBoxField.Location = new Point(70, 42);
            textBoxField.Name = "textBoxField";
            textBoxField.Size = new Size(200, 23);
            textBoxField.TabIndex = 7;
            // 
            // labelJournalQ
            // 
            labelJournalQ.AutoSize = true;
            labelJournalQ.Location = new Point(285, 44);
            labelJournalQ.Name = "labelJournalQ";
            labelJournalQ.Size = new Size(54, 15);
            labelJournalQ.TabIndex = 8;
            labelJournalQ.Text = "Журнал:";
            // 
            // textBoxJournal
            // 
            textBoxJournal.Location = new Point(345, 42);
            textBoxJournal.Name = "textBoxJournal";
            textBoxJournal.Size = new Size(200, 23);
            textBoxJournal.TabIndex = 9;
            // 
            // labelTopN
            // 
            labelTopN.AutoSize = true;
            labelTopN.Location = new Point(560, 44);
            labelTopN.Name = "labelTopN";
            labelTopN.Size = new Size(45, 15);
            labelTopN.TabIndex = 10;
            labelTopN.Text = "Топ-N:";
            // 
            // numericUpDownTop
            // 
            numericUpDownTop.Location = new Point(608, 42);
            numericUpDownTop.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownTop.Name = "numericUpDownTop";
            numericUpDownTop.Size = new Size(65, 23);
            numericUpDownTop.TabIndex = 11;
            numericUpDownTop.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // buttonQuery1
            // 
            buttonQuery1.Location = new Point(6, 78);
            buttonQuery1.Name = "buttonQuery1";
            buttonQuery1.Size = new Size(190, 28);
            buttonQuery1.TabIndex = 12;
            buttonQuery1.Text = "Статьи автора за период";
            buttonQuery1.Click += buttonQuery1_Click;
            // 
            // buttonQuery2
            // 
            buttonQuery2.Location = new Point(204, 78);
            buttonQuery2.Name = "buttonQuery2";
            buttonQuery2.Size = new Size(200, 28);
            buttonQuery2.TabIndex = 13;
            buttonQuery2.Text = "Соавторы автора за период";
            buttonQuery2.Click += buttonQuery2_Click;
            // 
            // buttonQuery3
            // 
            buttonQuery3.Location = new Point(412, 78);
            buttonQuery3.Name = "buttonQuery3";
            buttonQuery3.Size = new Size(185, 28);
            buttonQuery3.TabIndex = 14;
            buttonQuery3.Text = "Топ-N статей по области";
            buttonQuery3.Click += buttonQuery3_Click;
            // 
            // buttonQuery4
            // 
            buttonQuery4.Location = new Point(605, 78);
            buttonQuery4.Name = "buttonQuery4";
            buttonQuery4.Size = new Size(215, 28);
            buttonQuery4.TabIndex = 15;
            buttonQuery4.Text = "Кол-во статей (область/журнал/период)";
            buttonQuery4.Click += buttonQuery4_Click;
            // 
            // dataGridView4
            // 
            dataGridView4.AllowUserToAddRows = false;
            dataGridView4.AllowUserToDeleteRows = false;
            dataGridView4.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView4.Location = new Point(6, 135);
            dataGridView4.Name = "dataGridView4";
            dataGridView4.ReadOnly = true;
            dataGridView4.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView4.Size = new Size(830, 470);
            dataGridView4.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 100);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 100);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            // 
            // groupBox3
            // 
            groupBox3.Location = new Point(0, 0);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(200, 100);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            // 
            // groupBox4
            // 
            groupBox4.Location = new Point(0, 0);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(200, 100);
            groupBox4.TabIndex = 0;
            groupBox4.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 660);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "База данных научных статей";
            tabControl1.ResumeLayout(false);
            tabPageData.ResumeLayout(false);
            tabPageData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            tabPageQueries.ResumeLayout(false);
            panelParams.ResumeLayout(false);
            panelParams.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTop).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView4).EndInit();
            ResumeLayout(false);
        }

        // Controls
        private TabControl  tabControl1;
        private TabPage     tabPageData, tabPageQueries;
        private DataGridView dataGridView1, dataGridView2, dataGridView3, dataGridView4;
        private Button      buttonAddField, buttonAddAuthor, buttonAddArticle;
        private Label       labelFields, labelAuthors, labelArticles;
        private GroupBox    groupBox1, groupBox2, groupBox3, groupBox4;
        private Label       labelAuthorQ, labelFieldQ, labelJournalQ, labelFromQ, labelToQ, labelTopN;
        private TextBox     textBoxAuthor, textBoxField, textBoxJournal;
        private DateTimePicker dateTimePickerFrom, dateTimePickerTo;
        private NumericUpDown  numericUpDownTop;
        private Button      buttonQuery1, buttonQuery2, buttonQuery3, buttonQuery4;
        private Panel panelParams;
    }
}
