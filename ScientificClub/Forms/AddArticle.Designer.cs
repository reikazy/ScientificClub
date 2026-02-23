namespace scientific_club.Forms
{
    partial class AddArticle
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            comboBox1 = new ComboBox();
            numericUpDown1 = new NumericUpDown();
            checkedListBox1 = new CheckedListBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(155, 10);
            label1.Name = "label1";
            label1.Size = new Size(105, 15);
            label1.TabIndex = 0;
            label1.Text = "Название статьи *";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(155, 65);
            label2.Name = "label2";
            label2.Size = new Size(102, 15);
            label2.TabIndex = 2;
            label2.Text = "Дата публикации";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(160, 120);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 4;
            label3.Text = "Журнал";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(140, 175);
            label4.Name = "label4";
            label4.Size = new Size(101, 15);
            label4.TabIndex = 6;
            label4.Text = "Научная область";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(30, 232);
            label5.Name = "label5";
            label5.Size = new Size(95, 15);
            label5.TabIndex = 8;
            label5.Text = "Рейтинг (0–100):";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(155, 268);
            label6.Name = "label6";
            label6.Size = new Size(57, 15);
            label6.TabIndex = 11;
            label6.Text = "Авторы *";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(30, 30);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(310, 23);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(30, 140);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(310, 23);
            textBox2.TabIndex = 5;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(100, 85);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(175, 23);
            dateTimePicker1.TabIndex = 3;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Location = new Point(30, 195);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(310, 23);
            comboBox1.TabIndex = 7;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(145, 230);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(70, 23);
            numericUpDown1.TabIndex = 9;
            // 
            // checkedListBox1
            // 
            checkedListBox1.CheckOnClick = true;
            checkedListBox1.Location = new Point(30, 288);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(310, 94);
            checkedListBox1.TabIndex = 12;
            // 
            // button1
            // 
            button1.Location = new Point(145, 415);
            button1.Name = "button1";
            button1.Size = new Size(100, 28);
            button1.TabIndex = 13;
            button1.Text = "Добавить";
            button1.Click += Button1_Click;
            // 
            // AddArticle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(375, 470);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(dateTimePicker1);
            Controls.Add(label3);
            Controls.Add(textBox2);
            Controls.Add(label4);
            Controls.Add(comboBox1);
            Controls.Add(label5);
            Controls.Add(numericUpDown1);
            Controls.Add(label6);
            Controls.Add(checkedListBox1);
            Controls.Add(button1);
            Name = "AddArticle";
            Text = "Добавить статью";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label           label1, label2, label3, label4, label5, label6;
        private TextBox         textBox1, textBox2;
        private DateTimePicker  dateTimePicker1;
        private ComboBox        comboBox1;
        private NumericUpDown   numericUpDown1;
        private CheckedListBox  checkedListBox1;
        private Button          button1;
    }
}
