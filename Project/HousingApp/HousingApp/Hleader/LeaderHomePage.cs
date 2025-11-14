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

namespace HousingApp.Hleader
{
    public partial class LeaderHomePage : Form
    {
        
        AgreeementsUser agreeementsUser;
        ComplaintPage complaintPage;
        TasksCreationPage tasksPage;
        RulePage rulesPage;
        private Form main;
        private int id;
        public LeaderHomePage(Form back,int id)
        {
            agreeementsUser = new AgreeementsUser(this, id);
            complaintPage = new ComplaintPage(this);
            tasksPage = new TasksCreationPage(this,id);
            rulesPage = new RulePage(this);
            this .main = back;
            this.id = id;
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tasksPage.Show();
            this.Hide();
        }

        private void btnRules_Click(object sender, EventArgs e)
        {
            rulesPage.Show();
            this.Hide();
        }

        private void btnComplaint_Click(object sender, EventArgs e)
        {
            complaintPage.Show();
            this.Hide();
        }

        private void btnAgreement_Click(object sender, EventArgs e)
        {
            agreeementsUser.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
           
            main.Show();
            this.Hide();
        }

        private void LeaderHomePage_Load(object sender, EventArgs e)
        {

        }
    }
}
