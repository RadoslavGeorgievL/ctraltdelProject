using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HousingApp.User
{
    public partial class ComplaintPage : Form
    {
        private Form homePage;
        public ComplaintPage(Form parent)
        {
            InitializeComponent();
            this.homePage = parent;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            homePage.Show();
            this.Hide();           
        }

        private void btnSubmitComplaint_Click(object sender, EventArgs e)
        {
            HousingDbManager housingDbManager = new HousingDbManager();
            housingDbManager.AddComplaint(txtComplaintTitle.Text, rchtxtDescription.Text,dtpDateComplaint.Value);
            MessageBox.Show("Complaint submitted succesfully");
        }

        private void ComplaintPage_Load(object sender, EventArgs e)
        {

        }
    }
}
