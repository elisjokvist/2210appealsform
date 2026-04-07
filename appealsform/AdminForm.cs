// Eli Sjokvist T00692047
// April 7 2026
// COMP 2210-01 Final Project
// Admin form that displays all appeals in a dashboard and allows search

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace appealsform
{
    public partial class AdminForm : Form
    {
        // constructor
        public AdminForm()
        {
            InitializeComponent();
            SetupDashboard();
            LoadAllAppeals();

            // set up search button
            Button searchBtn = new Button { Text = "Search Keywords", Dock = DockStyle.Bottom };
            searchBtn.Click += SearchBtn_Click;
            this.Controls.Add(searchBtn);
        }

        // set up method for dashboard
        private void SetupDashboard()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // student info
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "StudentName", HeaderText = "Student Name", DataPropertyName = "StudentName", Width = 120 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "StudentID", HeaderText = "Student ID", DataPropertyName = "StudentID", Width = 80 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "StudentEmail", HeaderText = "Email", DataPropertyName = "StudentEmail", Width = 150 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "StudentPhone", HeaderText = "Phone", DataPropertyName = "StudentPhone", Width = 100 });

            // course info
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "CourseNum", HeaderText = "Course Number", DataPropertyName = "CourseNum", Width = 80 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "CourseTitle", HeaderText = "Course Title", DataPropertyName = "CourseTitle", Width = 120 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "InstructorName", HeaderText = "Instructor", DataPropertyName = "InstructorName", Width = 120 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Semester", HeaderText = "Semester", DataPropertyName = "Semester", Width = 80 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Year", HeaderText = "Course Year", DataPropertyName = "Year", Width = 80 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "OLDate", HeaderText = "Open Learning Start Date", DataPropertyName = "OLDate", Width = 100 });

            // appeal content
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "AppealSummary", HeaderText = "Appeal Summary", DataPropertyName = "AppealSummary", Width = 150 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Step1Outcome", HeaderText = "Step 1 Outcome", DataPropertyName = "Step1Outcome", Width = 120 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Step2Name", HeaderText = "Step 2 Name", DataPropertyName = "Step2Name", Width = 120 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Step2Outcome", HeaderText = "Step 2 Outcome", DataPropertyName = "Step2Outcome", Width = 120 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Step3Name", HeaderText = "Step 3 Name", DataPropertyName = "Step3Name", Width = 120 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Step3Outcome", HeaderText = "Step 3 Outcome", DataPropertyName = "Step3Outcome", Width = 120 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "ResolutionSought", HeaderText = "Resolution Sought", DataPropertyName = "ResolutionSought", Width = 150 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "Signature", HeaderText = "Signature", DataPropertyName = "Signature", Width = 120 });

            // submission info
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "SubmissionDate", HeaderText = "Submission Date", DataPropertyName = "SubmissionDate", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name = "FileName", HeaderText = "File Name", DataPropertyName = "FileName", Width = 100 });

            // wrap and auto-size
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.SortMode = DataGridViewColumnSortMode.Automatic;
        }
        // binding list to store appeals for display
        public BindingList<AppealCase> Appeals { get; set; } = new BindingList<AppealCase>();

        // method to load all appeals
        public void LoadAllAppeals()
        {
            string dir = Path.Combine(Application.StartupPath, "appeals");
            if (!Directory.Exists(dir)) return;

            Appeals.Clear();
            var loadedAppeals = new List<AppealCase>();

            // load every JSON except TEMP.json
            foreach (var file in Directory.GetFiles(dir, "*.json"))
            {
                if (Path.GetFileName(file).Equals("TEMP.json", StringComparison.OrdinalIgnoreCase))
                    continue;

                try
                {
                    string json = File.ReadAllText(file);
                    var appeal = JsonConvert.DeserializeObject<AppealCase>(json);
                    if (appeal == null) continue;

                    // store file name for display
                    appeal.FileName = Path.GetFileName(file);

                    loadedAppeals.Add(appeal);
                }
                catch { /* skip invalid files */ }
            }

            // sort by SubmissionDate descending (nulls last)
            var sortedAppeals = loadedAppeals
                .OrderByDescending(a => a.SubmissionDate ?? DateTime.MinValue)
                .ToList();

            // clear binding list and add sorted appeals
            Appeals.Clear();
            foreach (var appeal in sortedAppeals)
                Appeals.Add(appeal);

            // bind to DataGridView
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Appeals;

            // visual settings
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // format SubmissionDate column
            if (dataGridView1.Columns["SubmissionDate"] != null)
                dataGridView1.Columns["SubmissionDate"].DefaultCellStyle.Format = "yyyy-MM-dd";

            // make columns sortable
            foreach (DataGridViewColumn col in dataGridView1.Columns)
                col.SortMode = DataGridViewColumnSortMode.Automatic;
        }

        // method to allow search when button is clicked
        private void SearchBtn_Click(object sender, EventArgs e)
        {
            // prompt user for keyword
            string keyword = Microsoft.VisualBasic.Interaction.InputBox("Enter keyword:");

            // path to the Python script
            string scriptPath = Path.Combine(Application.StartupPath, "search_keywords.py");

            // error handling for finding the python file
            if (!File.Exists(scriptPath))
            {
                MessageBox.Show("Python script not found:\n" + scriptPath);
                return;
            }

            // detect Python executable
            string pythonExe = "python";
            try
            {
                var psiTest = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = pythonExe,
                    Arguments = "--version",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                var procTest = System.Diagnostics.Process.Start(psiTest);
                procTest.WaitForExit();
            }
            catch
            {
                pythonExe = "python3";
            }
            string appealsDir = Path.Combine(Application.StartupPath, "appeals");

            // set up program for running Python script
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = pythonExe,
                Arguments = $"\"{scriptPath}\" \"{appealsDir}\"",
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            try
            {
                using (var process = System.Diagnostics.Process.Start(psi))
                {
                    // send keyword to Python script
                    process.StandardInput.WriteLine(keyword);
                    process.StandardInput.Close();

                    // read output from script
                    string output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();

                    // display results
                    MessageBox.Show(output, "Search Results");
                }
            }

            // error catching for running Python
            catch (Exception ex)
            {
                MessageBox.Show("Error running Python script:\n" + ex.Message);
            }
        }
    }
}
