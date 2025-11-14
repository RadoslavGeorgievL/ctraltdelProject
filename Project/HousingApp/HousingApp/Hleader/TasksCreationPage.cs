using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HousingApp.Hleader
{
    public partial class TasksCreationPage : Form
    {
        private Form back;
        private int currentID;
        public TasksCreationPage(Form back ,int id)
        {
            InitializeComponent();
            this.currentID = id;
            this.back = back;
        }
        private void PopulatelstbJobs()
        {
            lstbJobs.Items.Clear();

            HousingDbManager housingDbManager = new HousingDbManager();
            List<Jobs> job = housingDbManager.GetJobs();

            foreach (Jobs jobs in job)
            {
                //string assignedPersonName = jobs.AssignedPerson != null ? jobs.AssignedPerson.Username : "Not assigned";
                lstbJobs.Items.Add($"{jobs.JobId} {jobs.JobName} [{jobs.DateEnd}]");
            }

        }
        private void PopulatelstbUsers()
        {
            lstbUsers.Items.Clear();
            lstbUsers.Items.Insert(0, "ID------Name------");

            HousingDbManager housingDbManager = new HousingDbManager();
            List<Person> users = housingDbManager.GetUsers();

            foreach (Person user in users)
            {
                if(user.Role == "user")
                {
                    lstbUsers.Items.Add($"{user.Id} {user.Username}");
                }
                 // Display the username
            }
        }
        private int ExtractID(string itemText)
        {
            if (string.IsNullOrEmpty(itemText))
            {
                return -1; // or throw an exception depending on how you want to handle it
            }

            // Split the string by space and take the first part
            var parts = itemText.Split(' ');
            if (parts.Length > 0 && int.TryParse(parts[0], out int id))
            {
                return id;
            }

            return -1; // or throw an exception if the format is incorrect
        }
        private void TasksCreationPage_Load(object sender, EventArgs e)
        {
            PopulatelstbJobs();
            PopulatelstbUsers();
        }

        private void btnCreateTask_Click(object sender, EventArgs e)
        {
            HousingDbManager housingDbManager = new HousingDbManager();
            housingDbManager.AddJob(txtbJobName.Text,rchtxtbJob.Text, DateTime.Now, dtpDateEnd.Value);
            PopulatelstbJobs(); 
        }

        private void lstbJobs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstbJobs.SelectedIndex >= 0)
            {
                string selectedJobText = lstbJobs.SelectedItem.ToString();
                string[] parts = selectedJobText.Split(' ');

                if (int.TryParse(parts[0], out int selectedJobID))
                {
                    HousingDbManager housingDbManager = new HousingDbManager();
                    Jobs job = housingDbManager.GetJobByID(selectedJobID);

                    txtbJobName.Text = job.JobName;
                    rchtxtbJob.Text = job.JobDescription;
                    //DateTime.Now = job.DateStart;
                    dtpDateEnd.Value = job.DateEnd;
                }
                else
                {
                    MessageBox.Show("Error.");
                }
            }

        }

        private void btnAssignJob_Click(object sender, EventArgs e)
        {
            if (lstbJobs.SelectedIndex == -1 || lstbUsers.SelectedIndex == -1)
            {
                MessageBox.Show("Please select both a task and a user.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Assuming ExtractID method extracts the ID from the list box item
            int selectedJobID = ExtractID(lstbJobs.SelectedItem.ToString());
            int selectedUserID = ExtractID(lstbUsers.SelectedItem.ToString());

            HousingDbManager housingDbManager = new HousingDbManager();
            Jobs selectedJob = housingDbManager.GetJobByID(selectedJobID);
            Person selectedUser = housingDbManager.GetPersonById(selectedUserID);

            if (selectedJob != null && selectedUser != null)
            {
                if (selectedJob.AssignedPerson != null && selectedJob.AssignedPerson.Id == selectedUser.Id)
                {
                    MessageBox.Show("This task is already being handled by the selected person.", "Assignment Redundant", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if (MessageBox.Show("Are you sure you want to assign/update this task?", "Confirm Assignment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        MessageBox.Show($"The user has been assigned successfully to the task");
                        selectedJob.AssignPerson(selectedUser); // This method still needs to do the actual assignment
                        PopulatelstbJobs(); // Refresh the job list
                    }
                }
            }
            else
            {
                MessageBox.Show("Error in finding selected job or user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            back.Show();
            this.Hide();
        }
    }
}
