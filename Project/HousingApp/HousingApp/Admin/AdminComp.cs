using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace HousingApp
{
    public partial class AdminComp : Form
    {
        private Form frmAdminpage;
        public AdminComp(Form parent)
        {
            InitializeComponent();
            this.frmAdminpage = parent;
        }

        private void AdminComp_Load(object sender, EventArgs e)
        {
            PopulateListBox();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            frmAdminpage.Show();
            this.Hide();
        }

        private void btnRemoveComplaint_Click(object sender, EventArgs e)
        {
            HousingDbManager housingDbManager = new HousingDbManager();
            if (lbComplaints.SelectedIndex > 0) // Check if an item is selected
            {
                string selectedComplaint = lbComplaints.SelectedItem.ToString();
                // Split the selected string to extract the ID part
                string[] parts = selectedComplaint.Split(' ');

                if (int.TryParse(parts[0], out int selectedId))
                {
                    housingDbManager.DeleteComplaint(selectedId);
                    rchtxtComplaints.Clear();
                    txtTitleComplaint.Clear();
                    MessageBox.Show("Complaint deleted successfully!");
                    // After deletion, you might want to update the list to reflect the changes
                    PopulateListBox();// Call the timer tick event to refresh the ListBox
                }
            }
        }
        private void PopulateListBox()
        {
            lbComplaints.Items.Clear();
            lbComplaints.Items.Insert(0, "ID------Name------");

            HousingDbManager housingDbManager = new HousingDbManager();
            List<Complaint> complaints = housingDbManager.GetComplaints();

            foreach (Complaint complaint in complaints)
            {
                lbComplaints.Items.Add($"{complaint.ComplaintId} {complaint.ComplaintName}"); // Display the complaint
            }
        }

        private void lbComplaints_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbComplaints.SelectedIndex > 0)
            {
                string selectedComplaint = lbComplaints.SelectedItem.ToString();
                string[] parts = selectedComplaint.Split(' ');

                if (int.TryParse(parts[0], out int selectedId))
                {
                    HousingDbManager housingDbManager = new HousingDbManager();
                    // Retrieve complaint details based on the selected ID
                    Complaint Complaint = housingDbManager.GetComplaintById(selectedId);

                    // Display the user details in TextBoxes
                    txtTitleComplaint.Text = Complaint.ComplaintName;
                    rchtxtComplaints.Text = Complaint.ComplaintDescription; // Assuming Password is a TextBox
                }
            }
            else
            {
                MessageBox.Show("Please select complaint to delete.");
            }
        }
    }
}
