namespace scientific_club.Forms
{
    partial class AddField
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
            textBox1 = new TextBox();
            button1  = new Button();
            SuspendLayout();

            // label1
            label1.AutoSize = true;
            label1.Location = new Point(130, 30);
            label1.Text     = "Название области";

            // textBox1
            textBox1.Location = new Point(60, 55);
            textBox1.Size     = new Size(250, 23);

            // button1
            button1.Location = new Point(130, 110);
            button1.Size     = new Size(100, 28);
            button1.Text     = "Добавить";
            button1.Click   += Button1_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(370, 180);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Text = "Добавить область";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label   label1;
        private TextBox textBox1;
        private Button  button1;
    }
}
