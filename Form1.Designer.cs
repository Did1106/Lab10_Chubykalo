namespace Lab10_Chubykalo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.rtb1 = new System.Windows.Forms.RichTextBox();
            this.rtb2 = new System.Windows.Forms.RichTextBox();
            this.rtb3 = new System.Windows.Forms.RichTextBox();
            this.btnStart1 = new System.Windows.Forms.Button();
            this.btnStop1 = new System.Windows.Forms.Button();
            this.btnStart2 = new System.Windows.Forms.Button();
            this.btnStop2 = new System.Windows.Forms.Button();
            this.btnStart3 = new System.Windows.Forms.Button();
            this.btnStop3 = new System.Windows.Forms.Button();
            this.btnStartAll = new System.Windows.Forms.Button();
            this.btnStopAll = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // rtb1
            this.rtb1.Location = new System.Drawing.Point(12, 12);
            this.rtb1.Name = "rtb1";
            this.rtb1.Size = new System.Drawing.Size(250, 300);
            this.rtb1.ReadOnly = true;

            // rtb2
            this.rtb2.Location = new System.Drawing.Point(275, 12);
            this.rtb2.Name = "rtb2";
            this.rtb2.Size = new System.Drawing.Size(250, 300);
            this.rtb2.ReadOnly = true;

            // rtb3
            this.rtb3.Location = new System.Drawing.Point(538, 12);
            this.rtb3.Name = "rtb3";
            this.rtb3.Size = new System.Drawing.Size(250, 300);
            this.rtb3.ReadOnly = true;

            // btnStart1
            this.btnStart1.Location = new System.Drawing.Point(12, 320);
            this.btnStart1.Size = new System.Drawing.Size(250, 30);
            this.btnStart1.Text = "Запустити 1 Поток (MMB)";
            this.btnStart1.Click += new System.EventHandler(this.btnStart1_Click);

            // btnStop1
            this.btnStop1.Location = new System.Drawing.Point(12, 355);
            this.btnStop1.Size = new System.Drawing.Size(250, 30);
            this.btnStop1.Text = "Зупинити 1 Поток";
            this.btnStop1.Click += new System.EventHandler(this.btnStop1_Click);

            // btnStart2
            this.btnStart2.Location = new System.Drawing.Point(275, 320);
            this.btnStart2.Size = new System.Drawing.Size(250, 30);
            this.btnStart2.Text = "Запустити 2 Поток (AR Hash)";
            this.btnStart2.Click += new System.EventHandler(this.btnStart2_Click);

            // btnStop2
            this.btnStop2.Location = new System.Drawing.Point(275, 355);
            this.btnStop2.Size = new System.Drawing.Size(250, 30);
            this.btnStop2.Text = "Зупинити 2 Поток";
            this.btnStop2.Click += new System.EventHandler(this.btnStop2_Click);

            // btnStart3
            this.btnStart3.Location = new System.Drawing.Point(538, 320);
            this.btnStart3.Size = new System.Drawing.Size(250, 30);
            this.btnStart3.Text = "Запустити 3 Поток (Плеса)";
            this.btnStart3.Click += new System.EventHandler(this.btnStart3_Click);

            // btnStop3
            this.btnStop3.Location = new System.Drawing.Point(538, 355);
            this.btnStop3.Size = new System.Drawing.Size(250, 30);
            this.btnStop3.Text = "Зупинити 3 Поток";
            this.btnStop3.Click += new System.EventHandler(this.btnStop3_Click);

            // btnStartAll
            this.btnStartAll.Location = new System.Drawing.Point(12, 400);
            this.btnStartAll.Size = new System.Drawing.Size(776, 40);
            this.btnStartAll.Text = "ЗАПУСТИТИ ВСІ ПОТОКИ";
            this.btnStartAll.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStartAll.Click += new System.EventHandler(this.btnStartAll_Click);

            // btnStopAll
            this.btnStopAll.Location = new System.Drawing.Point(12, 445);
            this.btnStopAll.Size = new System.Drawing.Size(776, 40);
            this.btnStopAll.Text = "ЗУПИНИТИ ВСІ ПОТОКИ";
            this.btnStopAll.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStopAll.Click += new System.EventHandler(this.btnStopAll_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.btnStopAll);
            this.Controls.Add(this.btnStartAll);
            this.Controls.Add(this.btnStop3);
            this.Controls.Add(this.btnStart3);
            this.Controls.Add(this.btnStop2);
            this.Controls.Add(this.btnStart2);
            this.Controls.Add(this.btnStop1);
            this.Controls.Add(this.btnStart1);
            this.Controls.Add(this.rtb3);
            this.Controls.Add(this.rtb2);
            this.Controls.Add(this.rtb1);
            this.Name = "Form1";
            this.Text = "Лабораторна 10 - Багатопотоковість (Варіант 25)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.RichTextBox rtb1;
        private System.Windows.Forms.RichTextBox rtb2;
        private System.Windows.Forms.RichTextBox rtb3;
        private System.Windows.Forms.Button btnStart1;
        private System.Windows.Forms.Button btnStop1;
        private System.Windows.Forms.Button btnStart2;
        private System.Windows.Forms.Button btnStop2;
        private System.Windows.Forms.Button btnStart3;
        private System.Windows.Forms.Button btnStop3;
        private System.Windows.Forms.Button btnStartAll;
        private System.Windows.Forms.Button btnStopAll;
    }
}