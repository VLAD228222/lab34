namespace WindowsFormsApp18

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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();

            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();

            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // textBox1
            this.textBox1.Location = new System.Drawing.Point(20, 20);

            // textBox2
            this.textBox2.Location = new System.Drawing.Point(20, 50);

            // textBox3
            this.textBox3.Location = new System.Drawing.Point(20, 80);

            // textBox4
            this.textBox4.Location = new System.Drawing.Point(20, 360);

            // button1
            this.button1.Location = new System.Drawing.Point(20, 120);
            this.button1.Text = "Додати";
            this.button1.Click += new System.EventHandler(this.button1_Click);

            // button2
            this.button2.Location = new System.Drawing.Point(20, 160);
            this.button2.Text = "Запис у файл";
            this.button2.Click += new System.EventHandler(this.button2_Click);

            // button3
            this.button3.Location = new System.Drawing.Point(20, 200);
            this.button3.Text = "Середній рейтинг";
            this.button3.Click += new System.EventHandler(this.button3_Click);

            // button5
            this.button5.Location = new System.Drawing.Point(20, 240);
            this.button5.Text = "Про автора";
            this.button5.Click += new System.EventHandler(this.button5_Click);

            // button4
            this.button4.Location = new System.Drawing.Point(20, 280);
            this.button4.Text = "Закрити";
            this.button4.Click += new System.EventHandler(this.button4_Click);

            // dataGridView1
            this.dataGridView1.Location = new System.Drawing.Point(220, 20);
            this.dataGridView1.Size = new System.Drawing.Size(420, 350);
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.Column1, this.Column2, this.Column3 });

            this.Column1.HeaderText = "Прізвище";
            this.Column2.HeaderText = "Рік вступу";
            this.Column3.HeaderText = "Рейтинг";

            // Form1
            this.ClientSize = new System.Drawing.Size(670, 420);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                textBox1, textBox2, textBox3, textBox4,
                button1, button2, button3, button5, button4,
                dataGridView1 });

            this.Text = "Робота зі студентами, Дейко Владислав";

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox textBox1, textBox2, textBox3, textBox4;
        private System.Windows.Forms.Button button1, button2, button3, button4, button5;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1, Column2, Column3;
    }
}
