using items;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace StudentClient
{
    public partial class Form2 : Form
    {
        private string URL = "http://localhost:3000";

        public Form2()
        {
            InitializeComponent();
        }

        // Query 1: List student names in specific grade and class
        private async void buttonThreshold_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            var client = new RestClient(URL);
            string grade = gradeTextBox.Text;
            string className = classTextBox.Text;

            if (string.IsNullOrEmpty(grade) || string.IsNullOrEmpty(className))
            {
                MessageBox.Show("Please enter both Grade and Class.");
                return;
            }

            var request = new RestRequest($"/query/students/{grade}/{className}", Method.GET);

            try
            {
                var response = await client.ExecuteAsync(request);
                if (response.IsSuccessful)
                {
                    var names = JsonConvert.DeserializeObject<List<string>>(response.Content);
                    listBox1.Items.Add($"--- Students in {grade}. {className} ---");
                    foreach (var name in names)
                    {
                        listBox1.Items.Add(name);
                    }
                }
                else
                {
                    MessageBox.Show("Failed to fetch student list.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        // Query 2: Get student count for each class in a grade
        private async void buttonMinMax_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            var client = new RestClient(URL);
            string grade = gradeTextBox.Text;

            if (string.IsNullOrEmpty(grade))
            {
                MessageBox.Show("Please enter a grade to see stats.");
                return;
            }

            var request = new RestRequest($"/query/stats/{grade}", Method.GET);

            try
            {
                var response = await client.ExecuteAsync(request);
                if (response.IsSuccessful)
                {
                    var stats = JsonConvert.DeserializeObject<List<ClassStat>>(response.Content);
                    listBox1.Items.Add($"--- Stats for Grade {grade} ---");
                    foreach (var stat in stats)
                    {
                        listBox1.Items.Add($"Class {stat.className}: {stat.student_count} students");
                    }
                }
                else
                {
                    MessageBox.Show("Failed to fetch statistics.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        // Query 3: Get teacher names for a subject
        private async void buttonMinTempsYear_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            var client = new RestClient(URL);
            string subject = subjectTextBox.Text;

            if (string.IsNullOrEmpty(subject))
            {
                MessageBox.Show("Please enter a subject (e.g., English Language).");
                return;
            }

            var request = new RestRequest($"/query/teachers/{subject}", Method.GET);

            try
            {
                var response = await client.ExecuteAsync(request);
                if (response.IsSuccessful)
                {
                    var teachers = JsonConvert.DeserializeObject<List<string>>(response.Content);
                    listBox1.Items.Add($"--- Teachers for {subject} ---");
                    if (teachers.Count == 0) listBox1.Items.Add("No teachers found.");
                    foreach (var name in teachers)
                    {
                        listBox1.Items.Add(name);
                    }
                }
                else
                {
                    MessageBox.Show("Failed to fetch teacher names.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void ClearTextBoxes()
        {
            classTextBox.Clear();
            gradeTextBox.Clear();
            subjectTextBox.Clear();
        }

        public class ClassStat
        {
            public int grade { get; set; }
            [JsonProperty("class")]
            public string className { get; set; }
            public int student_count { get; set; }
        }
    }
}