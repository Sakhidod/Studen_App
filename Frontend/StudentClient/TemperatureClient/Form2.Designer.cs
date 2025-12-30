namespace StudentClient
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.classTextBox = new System.Windows.Forms.TextBox();
            this.gradeTextBox = new System.Windows.Forms.TextBox();
            this.subjectTextBox = new System.Windows.Forms.TextBox();
            this.buttonThreshold = new System.Windows.Forms.Button();
            this.buttonMinMax = new System.Windows.Forms.Button();
            this.buttonMinTempsYear = new System.Windows.Forms.Button();
            this.labelClass = new System.Windows.Forms.Label();
            this.labelGrade = new System.Windows.Forms.Label();
            this.labelSubject = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // listBox1
            this.listBox1.Location = new System.Drawing.Point(30, 40);
            this.listBox1.Size = new System.Drawing.Size(400, 350);

            // classTextBox (was threshold)
            this.classTextBox.Location = new System.Drawing.Point(500, 50);
            this.classTextBox.Size = new System.Drawing.Size(150, 22);

            // gradeTextBox (was year)
            this.gradeTextBox.Location = new System.Drawing.Point(500, 110);
            this.gradeTextBox.Size = new System.Drawing.Size(150, 22);

            // subjectTextBox
            this.subjectTextBox.Location = new System.Drawing.Point(500, 170);
            this.subjectTextBox.Size = new System.Drawing.Size(150, 22);

            // Query Buttons
            this.buttonThreshold.Location = new System.Drawing.Point(500, 220);
            this.buttonThreshold.Size = new System.Drawing.Size(200, 40);
            this.buttonThreshold.Text = "1. List Students (By Class)";
            this.buttonThreshold.Click += new System.EventHandler(this.buttonThreshold_Click);

            this.buttonMinMax.Location = new System.Drawing.Point(500, 270);
            this.buttonMinMax.Size = new System.Drawing.Size(200, 40);
            this.buttonMinMax.Text = "2. Grade Statistics";
            this.buttonMinMax.Click += new System.EventHandler(this.buttonMinMax_Click);

            this.buttonMinTempsYear.Location = new System.Drawing.Point(500, 320);
            this.buttonMinTempsYear.Size = new System.Drawing.Size(200, 40);
            this.buttonMinTempsYear.Text = "3. Teachers by Subject";
            this.buttonMinTempsYear.Click += new System.EventHandler(this.buttonMinTempsYear_Click);

            // Labels
            this.labelClass.Location = new System.Drawing.Point(500, 30);
            this.labelClass.Text = "Class (A, B, C, D):";
            this.labelClass.AutoSize = true;

            this.labelGrade.Location = new System.Drawing.Point(500, 90);
            this.labelGrade.Text = "Grade (e.g. 12):";
            this.labelGrade.AutoSize = true;

            this.labelSubject.Location = new System.Drawing.Point(500, 150);
            this.labelSubject.Text = "Subject Name:";
            this.labelSubject.AutoSize = true;

            // Form2
            this.ClientSize = new System.Drawing.Size(750, 450);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.labelSubject, this.subjectTextBox, this.labelGrade, this.labelClass,
                this.buttonMinTempsYear, this.buttonMinMax, this.buttonThreshold,
                this.gradeTextBox, this.classTextBox, this.listBox1
            });
            this.Text = "Analytical Queries - Final Exams";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.TextBox classTextBox;
        private System.Windows.Forms.TextBox gradeTextBox;
        private System.Windows.Forms.TextBox subjectTextBox;
        private System.Windows.Forms.Button buttonThreshold;
        private System.Windows.Forms.Button buttonMinMax;
        private System.Windows.Forms.Button buttonMinTempsYear;
        private System.Windows.Forms.Label labelClass;
        private System.Windows.Forms.Label labelGrade;
        private System.Windows.Forms.Label labelSubject;
    }
}