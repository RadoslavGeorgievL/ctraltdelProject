using HousingApp.Admin;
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
    public partial class frmAdminpage : Form
    {
        AdminUser adminUser;
        AdminRules adminRules;
        AdminComp adminComplaints;
        private Form mainpage;
        private int id;
        public frmAdminpage(Form parent2, int adminID)
        {
            InitializeComponent();
            adminUser = new AdminUser(this);
            adminRules = new AdminRules(this);
            adminComplaints = new AdminComp(this);
            this.mainpage = parent2;
            this.id = adminID;
        }

        private void Adminpage_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
  
            this.Hide();
            adminUser.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            adminRules.Show();
            this.Hide();
        }

        private void btnComplaints_Click(object sender, EventArgs e)
        {
            adminComplaints.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Hide();
            mainpage.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            AdminAgreements aa = new AdminAgreements(this);
            this.Hide();
            aa.Show();
        }
    }
}
