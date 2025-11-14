using HousingApp.User;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HousingApp
{
    public partial class HomePage : Form
    {
        HousingDbManager housingDbManager;
        RulePage rulePage;
        ComplaintPage complaintPage;
        AgreeementsUser agreeementsUser;
        private Form mainpage;
        private int currentID;
        public HomePage(Form parent2, int id)
        {
            InitializeComponent();
            rulePage = new RulePage(this);
            complaintPage = new ComplaintPage(this);
            agreeementsUser = new AgreeementsUser(this,id);
            this.mainpage = parent2;
            housingDbManager = new HousingDbManager();
            currentID = id;
        }

        private void btnRules_Click(object sender, EventArgs e)
        {
            rulePage.Show();
            this.Hide();
        }

        private void btnComplaint_Click(object sender, EventArgs e)
        {
            complaintPage.Show();
            this.Hide();       
        }

        private void HomePage_Load(object sender, EventArgs e)
        {
            PopulateTaskListBox();
        }
        private void PopulateTaskListBox()
        {
            // Clear existing items
            lstbTasks.Items.Clear();

            //Get the list of tasks based on the user's role
            List<Jobs> tasks = housingDbManager.GetUserJobs(currentID);

            MessageBox.Show($"Number of tasks for {currentID}: {tasks.Count}");

            // Populate the ListBox with tasks
            foreach (Jobs task in tasks)
            {
                lstbTasks.Items.Add($"{task.JobId} {task.JobName} [{task.DateStart} - {task.DateEnd}]");
            }
        }
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Hide();
            mainpage.Show();
        }

        private void btnAgreement_Click(object sender, EventArgs e)
        {
            agreeementsUser.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (lstbTasks.SelectedIndex > -1)
            {
                // Extract the job ID from the selected item
                string selectedJobText = lstbTasks.SelectedItem.ToString();
                int jobID = ExtractJobID(selectedJobText);

                if (jobID != -1)
                {
                    // Get the job description
                    var job = housingDbManager.GetJobDesByID(jobID);
                    if (job != null)
                    {
                        MessageBox.Show(job.JobDescription);
                    }
                    else
                    {
                        MessageBox.Show("Job not found.");
                    }
                }
                else
                {
                    MessageBox.Show("Invalid job selection.");
                }
            }
            else
            {
                MessageBox.Show("Please select a job.");
            }
        }

        private int ExtractJobID(string jobText)
        {
            // Assuming the JobID is at the start of the string followed by a space
            var parts = jobText.Split(' ');
            if (parts.Length > 0 && int.TryParse(parts[0], out int jobID))
            {
                return jobID;
            }
            return -1; // Return -1 if the format is not as expected or JobID cannot be parsed
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (lstbTasks.SelectedIndex > -1)
            {
                // Extract the job ID from the selected item
                string selectedJobText = lstbTasks.SelectedItem.ToString();
                int jobID = ExtractJobID(selectedJobText);

                if (jobID != -1)
                {
                    HousingDbManager housingDbManager = new HousingDbManager();
                    housingDbManager.DeleteJob(jobID);
                    MessageBox.Show($"Job with ID {jobID} has been done.");

                    // Refresh the task list
                    PopulateTaskListBox();
                }
                else
                {
                    MessageBox.Show("Invalid job selection.");
                }
            }
            else
            {
                MessageBox.Show("Please select a job to do.");
            }
        }
    }
}
