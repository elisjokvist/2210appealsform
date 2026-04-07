// Eli Sjokvist T00692047
// April 7 2026
// COMP 2210-01 Final Project
// main form for student appeals submission system

using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;
using Microsoft.VisualBasic;

namespace appealsform
{
    public partial class Form1 : Form
    {
        private AppealCase currentAppeal;
        private AdminForm adminForm;
        private TextBox[] textBoxes;
        private string originalStudentID;
        private string lockedStudentID;
        private bool stage1Submitted = false;

        private DateTimePicker dtpSubmissionDate;

        // constructor
        public Form1()
        {
            InitializeComponent();
            InitializeTextBoxes();
            SetupSubmissionDate();
            LoadLastAppeal();
            LockPagesByStage();

            // if form is fully filled out, start a new form
            if (CheckIfPreviousAppealComplete())
            {
                ResetForm();
                currentAppeal.Stage = 0;
            }

            // assign button click handlers
            submitButton1.Click += SubmitStage1_Click;
            submitButton2.Click += SubmitStage2_Click;
            submitButton3.Click += SubmitStage3_Click;
            restartButton.Click += RestartButton_Click;
            skipButton.Click += SkipButton_Click;
        }

        // initialize the text boxes
        private void InitializeTextBoxes()
        {
            textBoxes = new TextBox[16]
            {
                studentName, studentEmail, studentID, studentPhone,
                courseNum, courseTitle, instructorName, appealSummary,
                step1Outcome, step2Name, step2Outcome, step3Name,
                step3Outcome, resolutionSought, signature, submissionDate
            };

            foreach (var tb in textBoxes)
                tb.TextChanged += (s, e) => AutoSave();
        }

        // set up submission date
        private void SetupSubmissionDate()
        {
            dtpSubmissionDate = new DateTimePicker
            {
                Name = "dtpSubmissionDate",
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd",
                Value = DateTime.Today,
                ShowUpDown = true
            };
            this.Controls.Add(dtpSubmissionDate);
        }

        // load previous appeal from TEMP.json
        private void LoadLastAppeal()
        {
            string dir = Path.Combine(Application.StartupPath, "appeals");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            string tempFile = Path.Combine(dir, "TEMP.json");

            // 1️⃣ if a TEMP.json exists, load in-progress form
            if (File.Exists(tempFile))
            {
                string json = File.ReadAllText(tempFile);
                currentAppeal = JsonConvert.DeserializeObject<AppealCase>(json);
                lockedStudentID = currentAppeal.StudentID;
            }
            else
            {
                // 2️⃣ if no TEMP, check for last completed appeal
                var allFiles = Directory.GetFiles(dir, "*.json")
                                        .Where(f => !f.EndsWith("TEMP.json"))
                                        .OrderBy(f => File.GetLastWriteTime(f))
                                        .ToArray();

                if (allFiles.Length > 0)
                {
                    string lastFile = allFiles.Last();
                    string json = File.ReadAllText(lastFile);
                    currentAppeal = JsonConvert.DeserializeObject<AppealCase>(json);

                    // if last form is fully completed (Stage = 3), start new empty form
                    if (currentAppeal.Stage >= 3)
                    {
                        currentAppeal = new AppealCase { SubmissionDate = DateTime.Today, Stage = 0 };
                        lockedStudentID = null;
                    }
                    else
                    {
                        // if last form is partial, reopen it
                        lockedStudentID = currentAppeal.StudentID;
                    }
                }
                else
                {
                    // no previous files at all -> new empty form
                    currentAppeal = new AppealCase { SubmissionDate = DateTime.Today, Stage = 0 };
                    lockedStudentID = null;
                }
            }

            // populate form and lock the page
            PopulateForm();
            LockPagesByStage();
        }

        // populate form
        private void PopulateForm()
        {
            if (currentAppeal == null)
                return;

            // page 1
            studentName.Text = currentAppeal.StudentName ?? "";
            studentEmail.Text = currentAppeal.StudentEmail ?? "";
            studentPhone.Text = currentAppeal.StudentPhone ?? "";
            studentID.Text = currentAppeal.StudentID ?? "";
            courseNum.Text = currentAppeal.CourseNum ?? "";
            courseTitle.Text = currentAppeal.CourseTitle ?? "";
            instructorName.Text = currentAppeal.InstructorName ?? "";
            appealSummary.Text = currentAppeal.AppealSummary ?? "";
            step1Outcome.Text = currentAppeal.Step1Outcome ?? "";

            // Semester radio buttons
            fallButton.Checked = currentAppeal.Semester == "Fall";
            winterButton.Checked = currentAppeal.Semester == "Winter";
            summerButton.Checked = currentAppeal.Semester == "Summer";

            // Year and OLDate
            courseYear.Text = currentAppeal.Year ?? "";
            OLDate.Text = currentAppeal.OLDate ?? "";

            // page 2
            step2Name.Text = currentAppeal.Step2Name ?? "";
            step2Outcome.Text = currentAppeal.Step2Outcome ?? "";

            // page 3
            step3Name.Text = currentAppeal.Step3Name ?? "";
            step3Outcome.Text = currentAppeal.Step3Outcome ?? "";
            resolutionSought.Text = currentAppeal.ResolutionSought ?? "";
            signature.Text = currentAppeal.Signature ?? "";
            dtpSubmissionDate.Value = currentAppeal.SubmissionDate ?? DateTime.Today;

            // lock pages - disable panels that are already submitted
            page1panel.Enabled = currentAppeal.Stage < 1;
            page2panel.Enabled = currentAppeal.Stage < 2;
            page3panel.Enabled = currentAppeal.Stage < 3;

            // grey out controls so users know they are locked
            foreach (Control c in page1panel.Controls) c.Enabled = page1panel.Enabled;
            foreach (Control c in page2panel.Controls) c.Enabled = page2panel.Enabled;
            foreach (Control c in page3panel.Controls) c.Enabled = page3panel.Enabled;
        }

        // autosave
        private void AutoSave()
        {
            try
            {
                string dir = Path.Combine(Application.StartupPath, "appeals");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                string tempFile = Path.Combine(dir, "TEMP.json");
                File.WriteAllText(tempFile, JsonConvert.SerializeObject(currentAppeal, Formatting.Indented));
            }
            catch { /* ignore autosave errors */ }
        }

        // lock pages
        private void LockPagesByStage()
        {
            if (currentAppeal == null) return;

            page1panel.Enabled = currentAppeal.Stage < 1;
            page2panel.Enabled = currentAppeal.Stage < 2;
            page3panel.Enabled = currentAppeal.Stage < 3;
        }

        // start form from beginning
        private void ResetForm()
        {
            // create a new empty AppealCase
            currentAppeal = new AppealCase
            {
                SubmissionDate = DateTime.Today,
                Stage = 0
            };

            // reset StudentID tracking
            originalStudentID = null;
            lockedStudentID = null;
            stage1Submitted = false;

            // clear all textboxes
            foreach (var tb in textBoxes)
                tb.Text = "";

            // unlock all panels so user can start fresh
            page1panel.Enabled = true;
            page2panel.Enabled = true;
            page3panel.Enabled = true;

            // visually enable all controls inside panels
            foreach (Control c in page1panel.Controls) c.Enabled = true;
            foreach (Control c in page2panel.Controls) c.Enabled = true;
            foreach (Control c in page3panel.Controls) c.Enabled = true;

            // uncheck any checkboxes if you have them
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;

            // reset the submission date picker
            dtpSubmissionDate.Value = DateTime.Today;

            // delete TEMP.json since the new form starts fresh
            DeleteTempAppeal();
        }

        // check for status of previous appeal
        private bool CheckIfPreviousAppealComplete()
        {
            return currentAppeal != null &&
                   !string.IsNullOrWhiteSpace(currentAppeal.StudentName) &&
                   !string.IsNullOrWhiteSpace(currentAppeal.CourseNum) &&
                   !string.IsNullOrWhiteSpace(currentAppeal.ResolutionSought) &&
                   currentAppeal.Stage >= 3;
        }

        // save appeal
        private void SaveAppeal()
        {
            try
            {
                string dir = Path.Combine(Application.StartupPath, "appeals");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                string baseFileName = currentAppeal.StudentID;
                string fileName = Path.Combine(dir, baseFileName + ".json");

                // if fully completed and file already exists, add _v2, _v3 etc.
                if (currentAppeal.Stage >= 3 && File.Exists(fileName))
                {
                    int version = 2;
                    string newFile;
                    do
                    {
                        newFile = Path.Combine(dir, $"{baseFileName}_v{version}.json");
                        version++;
                    } while (File.Exists(newFile));

                    fileName = newFile;
                }

                // write final JSON
                File.WriteAllText(fileName, JsonConvert.SerializeObject(currentAppeal, Formatting.Indented));

                // delete TEMP after full submission
                if (currentAppeal.Stage >= 3)
                {
                    DeleteTempAppeal();
                }
                else
                {
                    // for partial forms, save TEMP
                    SaveTempAppeal();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving appeal: {ex.Message}");
            }
        }

        // submit stage 1
        private void SubmitStage1_Click(object sender, EventArgs e)
        {
            if (!ValidateStage1())
                return;

            // save Page 1 fields to currentAppeal
            currentAppeal.StudentName = studentName.Text;
            currentAppeal.StudentEmail = studentEmail.Text;
            currentAppeal.StudentPhone = studentPhone.Text;
            currentAppeal.StudentID = studentID.Text;
            currentAppeal.CourseNum = courseNum.Text;
            currentAppeal.CourseTitle = courseTitle.Text;
            currentAppeal.InstructorName = instructorName.Text;
            currentAppeal.AppealSummary = appealSummary.Text;
            currentAppeal.Step1Outcome = step1Outcome.Text;

            // Semester
            currentAppeal.Semester = fallButton.Checked ? "Fall" :
                                     winterButton.Checked ? "Winter" :
                                     summerButton.Checked ? "Summer" : null;

            // Year and OLDate
            currentAppeal.Year = courseYear.Text;
            currentAppeal.OLDate = OLDate.Text;

            // update stage
            currentAppeal.Stage = Math.Max(currentAppeal.Stage, 1);

            // save to file
            SaveAppeal();

            // lock page 1 now that it’s submitted
            LockPagesByStage();

            MessageBox.Show("Page 1 submitted successfully. Page 1 is now locked.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        // submit stage 2

        private void SubmitStage2_Click(object sender, EventArgs e)
        {
            if (currentAppeal.Stage < 1)
            {
                MessageBox.Show("Complete Stage 1 first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateStage2()) return;

            // map Stage 2 fields
            currentAppeal.Step1Outcome = textBoxes[8].Text;
            currentAppeal.Step2Name = textBoxes[9].Text;
            currentAppeal.Step2Outcome = textBoxes[10].Text;
            currentAppeal.Step3Name = step3Name.Text;
            currentAppeal.Step3Outcome = step3Outcome.Text;

            // persist Stage 1 fields again
            currentAppeal.StudentName = textBoxes[0].Text;
            currentAppeal.StudentEmail = textBoxes[1].Text;
            currentAppeal.StudentID = textBoxes[2].Text;
            currentAppeal.StudentPhone = textBoxes[3].Text;
            currentAppeal.CourseNum = textBoxes[4].Text;
            currentAppeal.CourseTitle = textBoxes[5].Text;
            currentAppeal.InstructorName = textBoxes[6].Text;
            currentAppeal.AppealSummary = textBoxes[7].Text;

            // Semester/Year or OLDate
            if (fallButton.Checked) currentAppeal.Semester = "Fall";
            else if (winterButton.Checked) currentAppeal.Semester = "Winter";
            else if (summerButton.Checked) currentAppeal.Semester = "Summer";

            currentAppeal.Year = courseYear.Text;
            currentAppeal.OLDate = OLDate.Text;

            // stage update
            currentAppeal.Stage = 2;

            // save TEMP
            SaveTempAppeal();

            // lock pages based on stage
            LockPagesByStage();

            MessageBox.Show("Stage 2 submitted successfully. Page 2 is now locked.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // submit stage 3
        private void SubmitStage3_Click(object sender, EventArgs e)
        {
            if (!ValidateStage3())
                return;

            // save page 3 fields to currentAppeal
            currentAppeal.Step3Name = step3Name.Text.Trim();
            currentAppeal.Step3Outcome = step3Outcome.Text.Trim();
            currentAppeal.ResolutionSought = resolutionSought.Text.Trim();
            currentAppeal.Signature = signature.Text.Trim();

            // save submission date
            currentAppeal.SubmissionDate = dtpSubmissionDate.Value;

            // update stage
            currentAppeal.Stage = Math.Max(currentAppeal.Stage, 3);

            // save appeal to file
            SaveAppeal();

            // lock pages
            LockPagesByStage();

            MessageBox.Show("Page 3 submitted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // auto-open AdminForm
            if (adminForm == null || adminForm.IsDisposed)
            {
                adminForm = new AdminForm();
                adminForm.Show();
            }
            else
            {
                adminForm.BringToFront();
            }

            // hide Form1
            this.Hide();
        }

        // restart form button
        private void RestartButton_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Start a new form? Unsaved changes will be lost.",
                                         "Confirm Restart", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
                ResetForm();
        }

        // button to skip to admin
        private void SkipButton_Click(object sender, EventArgs e)
        {
            string pwd = Interaction.InputBox("Enter admin password:", "Admin Access");
            if (pwd != "password")
            {
                MessageBox.Show("Incorrect password.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (adminForm == null || adminForm.IsDisposed)
            {
                adminForm = new AdminForm();
                adminForm.Show();
            }
            else
                adminForm.BringToFront();

            this.Hide();
        }

        // validate methods for each page
        private bool ValidateStage1()
        {
            // C=check required Page 1 textboxes
            if (string.IsNullOrWhiteSpace(studentName.Text) ||
                string.IsNullOrWhiteSpace(studentEmail.Text) ||
                string.IsNullOrWhiteSpace(studentID.Text) ||
                string.IsNullOrWhiteSpace(studentPhone.Text) ||
                string.IsNullOrWhiteSpace(courseNum.Text) ||
                string.IsNullOrWhiteSpace(courseTitle.Text) ||
                string.IsNullOrWhiteSpace(instructorName.Text) ||
                string.IsNullOrWhiteSpace(appealSummary.Text))
            {
                MessageBox.Show("Please fill out all required fields on Page 1.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // check semester+year or OLDate
            bool semesterSelected = fallButton.Checked || winterButton.Checked || summerButton.Checked;
            bool yearFilled = !string.IsNullOrWhiteSpace(courseYear.Text);
            bool olDateFilled = !string.IsNullOrWhiteSpace(OLDate.Text);

            if (!(semesterSelected && yearFilled) && !olDateFilled)
            {
                MessageBox.Show("Please select a semester and enter a year, or fill out the Open Learning start date.",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool ValidateStage2()
        {
            // stage 2 cannot submit unless Stage 1 is complete
            if (currentAppeal.Stage < 1)
            {
                MessageBox.Show("Please complete Stage 1 before submitting Stage 2.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // ensure all 5 required textboxes are filled
            TextBox[] stage2Boxes = new TextBox[]
            {
        step1Outcome,  // textbox 1
        step2Name,     // textbox 2
        step2Outcome,  // textbox 3
        step3Name,     // textbox 4
        step3Outcome   // textbox 5
            };

            foreach (var tb in stage2Boxes)
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    MessageBox.Show("Please fill out all required fields on Page 2.", "Validation Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        private bool ValidateStage3()
        {
            // stage 3 cannot submit unless Stage 2 is complete
            if (currentAppeal.Stage < 2)
            {
                MessageBox.Show("Please complete Stage 2 before submitting Stage 3.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // required Page 3 fields
            if (string.IsNullOrWhiteSpace(resolutionSought.Text) ||
                string.IsNullOrWhiteSpace(signature.Text))
            {
                MessageBox.Show("Please fill out all required fields on Page 3.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // check if submission date is set
            if (dtpSubmissionDate.Value == null || dtpSubmissionDate.Value == DateTime.MinValue)
            {
                var result = MessageBox.Show(
                    "Submission date is not set. Do you want to auto-fill today's date?",
                    "Date Missing",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    dtpSubmissionDate.Value = DateTime.Today;
                }
                else
                {
                    // user chose not to auto-fill so cancel submission
                    return false;
                }
            }

            // all checkboxes must be checked
            CheckBox[] requiredCheckboxes = new CheckBox[] { checkBox1, checkBox2, checkBox3, checkBox4 };
            if (!requiredCheckboxes.All(cb => cb.Checked))
            {
                MessageBox.Show("Please ensure all checkboxes on Page 3 are checked.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // save temporary appeal
        private void SaveTempAppeal()
        {
            try
            {
                string dir = Path.Combine(Application.StartupPath, "appeals");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                string tempFile = Path.Combine(dir, "TEMP.json");
                File.WriteAllText(tempFile, JsonConvert.SerializeObject(currentAppeal, Formatting.Indented));
            }
            catch { /* ignore autosave errors */ }
        }

        // delete temporary appeal once permanently saved
        private void DeleteTempAppeal()
        {
            try
            {
                string tempFile = Path.Combine(Application.StartupPath, "appeals", "TEMP.json");
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
            catch { /* ignore errors */ }
        }
    }
}