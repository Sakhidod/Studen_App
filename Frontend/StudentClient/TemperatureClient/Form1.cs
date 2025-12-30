using System;
using System.Collections.Generic;
using System.Windows.Forms;
using RestSharp;
using Newtonsoft.Json;
using StudentClient;

namespace items
{
    public partial class Form1 : Form
    {
        private string URL = "http://localhost:3000";
        private string accessToken;
        public static Form1 instance;

        public Form1()
        {
            InitializeComponent();
            instance = this;
        }

        public string AccessToken
        {
            get { return accessToken; }
            set { accessToken = value; }
        }

        public void SetAccessToken(string token)
        {
            this.accessToken = token;
        }

        private void IncludeAuthToken(RestRequest request)
        {
            if (!string.IsNullOrEmpty(AccessToken))
            {
                request.AddHeader("Authorization", $"Bearer {AccessToken}");
            }
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm(this, $"{URL}/login");
            loginForm.ShowDialog();
        }

        // GET All Exams
        private async void buttonFetchRecords_Click(object sender, EventArgs e)
        {
            var client = new RestClient(URL);
            // Changed endpoint to "exams" to fetch the full list
            var request = new RestRequest("exams", Method.GET);

            try
            {
                var response = await client.ExecuteAsync(request);
                if (response.IsSuccessful)
                {
                    // Deserializing as a List instead of a single object
                    var exams = JsonConvert.DeserializeObject<List<ExamRecord>>(response.Content);

                    listBox1.Items.Clear();
                    foreach (var exam in exams)
                    {
                        listBox1.Items.Add($"ID: {exam.id} | Subject: {exam.subject} | Committee: {exam.committee} | Student: {exam.candidateid}");
                    }

                    if (exams.Count == 0)
                    {
                        listBox1.Items.Add("No exam records found in the database.");
                    }
                }
                else
                {
                    MessageBox.Show("Failed to retrieve exams from the server.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        // POST --- Create Exam (Protected)
        private async void buttonCreate_Click(object sender, EventArgs e)
        {
            var client = new RestClient(URL);
            var request = new RestRequest("exams", Method.POST);
            IncludeAuthToken(request);

            // Basic validation
            if (string.IsNullOrEmpty(idTextBox.Text) || string.IsNullOrEmpty(candidateidTextBox.Text))
            {
                MessageBox.Show("ID and Candidate ID must be numeric.");
                return;
            }

            var newExam = new
            {
                id = int.Parse(idTextBox.Text),
                committee = committeeTextBox.Text,
                subject = subjectTextBox.Text,
                candidateid = int.Parse(candidateidTextBox.Text),
                teacherid = teacheridTextBox.Text
            };

            request.AddJsonBody(newExam);

            try
            {
                var response = await client.ExecuteAsync(request);
                if (response.IsSuccessful)
                {
                    MessageBox.Show("Exam record created successfully");
                    buttonFetchRecords_Click(null, null); // Refresh list
                }
                else
                {
                    MessageBox.Show("Error creating record. Ensure you are logged in.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        // PUT -- Update Exam (Protected)
        private async void buttonUpdate_Click(object sender, EventArgs e)
        {
            string id = idTextBox.Text;
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("ID cannot be empty for updates.");
                return;
            }

            var client = new RestClient(URL);
            var request = new RestRequest($"exams/{id}", Method.PUT);
            IncludeAuthToken(request);

            var updatedExam = new
            {
                committee = committeeTextBox.Text,
                subject = subjectTextBox.Text,
                candidateid = int.Parse(candidateidTextBox.Text),
                teacherid = teacheridTextBox.Text
            };

            request.AddJsonBody(updatedExam);

            try
            {
                var response = await client.ExecuteAsync(request);
                if (response.IsSuccessful)
                {
                    MessageBox.Show("Exam record updated successfully");
                    buttonFetchRecords_Click(null, null); // Refresh list
                }
                else
                {
                    MessageBox.Show("Error updating record. Ensure you are logged in.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        // DELETE -- Delete Exam (Protected)
        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            string id = idTextBox.Text;
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("ID cannot be empty for deletion.");
                return;
            }

            var client = new RestClient(URL);
            var request = new RestRequest($"exams/{id}", Method.DELETE);
            IncludeAuthToken(request);

            try
            {
                var response = await client.ExecuteAsync(request);
                if (response.IsSuccessful)
                {
                    MessageBox.Show("Exam record deleted successfully");
                    buttonFetchRecords_Click(null, null); // Refresh list
                }
                else
                {
                    MessageBox.Show("Error deleting record. Ensure you are logged in.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }

        public class ExamRecord
        {
            public int id { get; set; }
            public string committee { get; set; }
            public string subject { get; set; }
            public int candidateid { get; set; }
            public string teacherid { get; set; }
        }
    }
}