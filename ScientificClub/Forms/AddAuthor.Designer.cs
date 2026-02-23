namespace scientific_club.Forms
{
    partial class AddAuthor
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
            label1   = new Label();
            label2   = new Label();
            label3   = new Label();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            button1  = new Button();
            SuspendLayout();

            // label1
            label1.AutoSize = true;
            label1.Location = new Point(160, 15);
            label1.Text     = "ФИО";

            // textBox1
            textBox1.Location = new Point(60, 35);
            textBox1.Size     = new Size(250, 23);

            // label2
            label2.AutoSize = true;
            label2.Location = new Point(140, 75);
            label2.Text     = "Учёное звание";

            // comboBox1
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Location      = new Point(60, 95);
            comboBox1.Size          = new Size(250, 23);
            comboBox1.Items.AddRange(new object[]
            {
                "— не указано —", "Профессор", "Доцент",
                "Старший научный сотрудник", "Научный сотрудник",
                "Младший научный сотрудник", "Академик РАН"
            });
            comboBox1.SelectedIndex = 0;

            // label3
            label3.AutoSize = true;
            label3.Location = new Point(155, 135);
            label3.Text     = "Должность";

            // comboBox2
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.Location      = new Point(60, 155);
            comboBox2.Size          = new Size(250, 23);
            comboBox2.Items.AddRange(new object[]
            {
                "— не указана —", "Зав. кафедрой", "Декан факультета",
                "Директор института", "Руководитель лаборатории",
                "Заместитель директора", "Ведущий исследователь", "Старший преподаватель"
            });
            comboBox2.SelectedIndex = 0;

            // button1
            button1.Location = new Point(140, 210);
            button1.Size     = new Size(100, 28);
            button1.Text     = "Добавить";
            button1.Click   += Button1_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(370, 280);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(comboBox1);
            Controls.Add(label3);
            Controls.Add(comboBox2);
            Controls.Add(button1);
            Text = "Добавить автора";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label    label1, label2, label3;
        private TextBox  textBox1;
        private ComboBox comboBox1, comboBox2;
        private Button   button1;
    }
}
