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
    public partial class RulePage : Form
    {
        private Form homePage;
        public RulePage(Form parent)
        {
            InitializeComponent();
            this.homePage = parent;
        }

        private void RulePage_Load(object sender, EventArgs e)
        {
            richTextBox1.Text = null;

            HousingDbManager housingDbManager = new HousingDbManager();
            List<Rule> rule = housingDbManager.GetRules();
            

            string allRules = "";
            foreach (Rule rules in rule)
            {
                string formatteddate = rules.Daterule.ToString("yyyy - MM - dd");
                allRules += ($" [{formatteddate}] {rules.Name} - {rules.Description} \n\n");
                richTextBox1.Text = allRules;// Display the username
            }
            richTextBox1.ReadOnly = true;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {           
            this.Hide();
            homePage.Show();
        }
    }
}
