using HousingApp.Hleader;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace HousingApp
{
    public partial class frmLoginPage : Form
    {
        HomePage homePage;
        frmAdminpage adminPage;
        LeaderHomePage leaderHomePage;

        public frmLoginPage()
        {
            InitializeComponent();

            homePage = new HomePage(this, 0);
            adminPage = new frmAdminpage(this, 0);
            leaderHomePage = new LeaderHomePage(this, 0);
            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;
            label2.Parent = pictureBox1;
            label2.BackColor = Color.Transparent;
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            try
            {
                string username = textBox1.Text;
                string password = textBox2.Text;
                HousingDbManager housingDb = new HousingDbManager();
                string role = housingDb.GetUserRole(username, password);
                int userId = housingDb.GetUserID(username, password);

                if (role == "admin")
                {
                    adminPage = new frmAdminpage(this, userId);
                    adminPage.Show();
                    this.Hide();
                }
                else if (role == "Hleader")
                {
                    leaderHomePage = new LeaderHomePage(this,userId);
                    leaderHomePage.Show();
                    this.Hide();
                }
                else if (role != null)
                {
                    homePage = new HomePage(this, userId);
                    homePage.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void frmLoginPage_Load(object sender, EventArgs e)
        {

        }
    }
}
