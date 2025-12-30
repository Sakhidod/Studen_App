namespace items
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button loginButton;
        private System.Windows.Forms.TextBox committeeTextBox;
        private System.Windows.Forms.TextBox subjectTextBox;
        private System.Windows.Forms.TextBox candidateidTextBox;
        private System.Windows.Forms.TextBox teacheridTextBox;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button buttonFetchRecords;
        private System.Windows.Forms.Button buttonCreate;
        private System.Windows.Forms.Button buttonUpdate;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Label committeeLabel;
        private System.Windows.Forms.Label subjectLabel;
        private System.Windows.Forms.Label candidateidLabel;
        private System.Windows.Forms.Label teacheridLabel;
        private System.Windows.Forms.Label idLabel;
        private System.Windows.Forms.TextBox idTextBox;
        private System.Windows.Forms.Button button1;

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
            this.loginButton = new System.Windows.Forms.Button();
            this.committeeTextBox = new System.Windows.Forms.TextBox();
            this.subjectTextBox = new System.Windows.Forms.TextBox();
            this.candidateidTextBox = new System.Windows.Forms.TextBox();
            this.teacheridTextBox = new System.Windows.Forms.TextBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.buttonFetchRecords = new System.Windows.Forms.Button();
            this.buttonCreate = new System.Windows.Forms.Button();
            this.buttonUpdate = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.committeeLabel = new System.Windows.Forms.Label();
            this.subjectLabel = new System.Windows.Forms.Label();
            this.candidateidLabel = new System.Windows.Forms.Label();
            this.teacheridLabel = new System.Windows.Forms.Label();
            this.idLabel = new System.Windows.Forms.Label();
            this.idTextBox = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // loginButton
            // 
            this.loginButton.Location = new System.Drawing.Point(20, 20);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(120, 30);
            this.loginButton.TabIndex = 1;
            this.loginButton.Text = "Login";
            this.loginButton.Click += new System.EventHandler(this.loginButton_Click);
            // 
            // committeeTextBox
            // 
            this.committeeTextBox.Location = new System.Drawing.Point(20, 90);
            this.committeeTextBox.Name = "committeeTextBox";
            this.committeeTextBox.Size = new System.Drawing.Size(149, 26);
            this.committeeTextBox.TabIndex = 2;
            // 
            // subjectTextBox
            // 
            this.subjectTextBox.Location = new System.Drawing.Point(20, 150);
            this.subjectTextBox.Name = "subjectTextBox";
            this.subjectTextBox.Size = new System.Drawing.Size(149, 26);
            this.subjectTextBox.TabIndex = 3;
            // 
            // candidateidTextBox
            // 
            this.candidateidTextBox.Location = new System.Drawing.Point(20, 210);
            this.candidateidTextBox.Name = "candidateidTextBox";
            this.candidateidTextBox.Size = new System.Drawing.Size(149, 26);
            this.candidateidTextBox.TabIndex = 4;
            // 
            // teacheridTextBox
            // 
            this.teacheridTextBox.Location = new System.Drawing.Point(20, 270);
            this.teacheridTextBox.Name = "teacheridTextBox";
            this.teacheridTextBox.Size = new System.Drawing.Size(149, 26);
            this.teacheridTextBox.TabIndex = 5;
            // 
            // listBox1
            // 
            this.listBox1.ItemHeight = 20;
            this.listBox1.Location = new System.Drawing.Point(200, 70);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(350, 224);
            this.listBox1.TabIndex = 6;
            // 
            // buttonFetchRecords
            // 
            this.buttonFetchRecords.Location = new System.Drawing.Point(20, 310);
            this.buttonFetchRecords.Name = "buttonFetchRecords";
            this.buttonFetchRecords.Size = new System.Drawing.Size(135, 34);
            this.buttonFetchRecords.TabIndex = 7;
            this.buttonFetchRecords.Text = "Fetch All Exams";
            this.buttonFetchRecords.Click += new System.EventHandler(this.buttonFetchRecords_Click);
            // 
            // buttonCreate
            // 
            this.buttonCreate.Location = new System.Drawing.Point(20, 350);
            this.buttonCreate.Name = "buttonCreate";
            this.buttonCreate.Size = new System.Drawing.Size(75, 23);
            this.buttonCreate.TabIndex = 8;
            this.buttonCreate.Text = "Create Exam";
            this.buttonCreate.Click += new System.EventHandler(this.buttonCreate_Click);
            // 
            // buttonUpdate
            // 
            this.buttonUpdate.Location = new System.Drawing.Point(20, 390);
            this.buttonUpdate.Name = "buttonUpdate";
            this.buttonUpdate.Size = new System.Drawing.Size(75, 23);
            this.buttonUpdate.TabIndex = 9;
            this.buttonUpdate.Text = "Update Exam";
            this.buttonUpdate.Click += new System.EventHandler(this.buttonUpdate_Click);
            // 
            // buttonDelete
            // 
            this.buttonDelete.Location = new System.Drawing.Point(20, 430);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(75, 23);
            this.buttonDelete.TabIndex = 10;
            this.buttonDelete.Text = "Delete Exam";
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // committeeLabel
            // 
            this.committeeLabel.Location = new System.Drawing.Point(20, 70);
            this.committeeLabel.Name = "committeeLabel";
            this.committeeLabel.Size = new System.Drawing.Size(100, 23);
            this.committeeLabel.TabIndex = 11;
            this.committeeLabel.Text = "Committee:";
            // 
            // subjectLabel
            // 
            this.subjectLabel.Location = new System.Drawing.Point(20, 130);
            this.subjectLabel.Name = "subjectLabel";
            this.subjectLabel.Size = new System.Drawing.Size(100, 23);
            this.subjectLabel.TabIndex = 12;
            this.subjectLabel.Text = "Subject:";
            // 
            // candidateidLabel
            // 
            this.candidateidLabel.Location = new System.Drawing.Point(20, 190);
            this.candidateidLabel.Name = "candidateidLabel";
            this.candidateidLabel.Size = new System.Drawing.Size(100, 23);
            this.candidateidLabel.TabIndex = 13;
            this.candidateidLabel.Text = "Candidate ID:";
            // 
            // teacheridLabel
            // 
            this.teacheridLabel.Location = new System.Drawing.Point(20, 250);
            this.teacheridLabel.Name = "teacheridLabel";
            this.teacheridLabel.Size = new System.Drawing.Size(100, 23);
            this.teacheridLabel.TabIndex = 14;
            this.teacheridLabel.Text = "Teacher ID:";
            // 
            // idLabel
            // 
            this.idLabel.Location = new System.Drawing.Point(162, 28);
            this.idLabel.Name = "idLabel";
            this.idLabel.Size = new System.Drawing.Size(32, 23);
            this.idLabel.TabIndex = 15;
            this.idLabel.Text = "ID:";
            // 
            // idTextBox
            // 
            this.idTextBox.Location = new System.Drawing.Point(200, 25);
            this.idTextBox.Name = "idTextBox";
            this.idTextBox.Size = new System.Drawing.Size(100, 26);
            this.idTextBox.TabIndex = 16;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(250, 310);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(300, 150);
            this.button1.TabIndex = 0;
            this.button1.Text = "Queries";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(600, 500);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.loginButton);
            this.Controls.Add(this.committeeTextBox);
            this.Controls.Add(this.subjectTextBox);
            this.Controls.Add(this.candidateidTextBox);
            this.Controls.Add(this.teacheridTextBox);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.buttonFetchRecords);
            this.Controls.Add(this.buttonCreate);
            this.Controls.Add(this.buttonUpdate);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.committeeLabel);
            this.Controls.Add(this.subjectLabel);
            this.Controls.Add(this.candidateidLabel);
            this.Controls.Add(this.teacheridLabel);
            this.Controls.Add(this.idLabel);
            this.Controls.Add(this.idTextBox);
            this.Name = "Form1";
            this.Text = "Exams Management";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}