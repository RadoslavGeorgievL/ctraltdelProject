using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

using System.Threading.Tasks;
using System.Windows.Forms;

namespace HousingApp.Admin
{
    public partial class AdminAgreements : Form
    {
        private List<Agreements> agreements = new List<Agreements>();
        private frmAdminpage adminpage;
        public AdminAgreements(frmAdminpage adminpage)
        {
            InitializeComponent();
            PopulateListBoxWithAgreements();
            this.adminpage = adminpage;
        }
        private void SetAdminDecisionForSelectedAgreement(bool decision)
        {
            if (lbAgreements.SelectedItem != null)
            {
                var selectedAgreement = agreements[lbAgreements.SelectedIndex];

                if (selectedAgreement != null)
                {
                    HousingDbManager housingDbManager = new HousingDbManager();
                    housingDbManager.SetAdminDecision(selectedAgreement.AgreementId, decision);
                    PopulateListBoxWithAgreements(); // Refresh the list
                }
                else
                {
                    MessageBox.Show("Invalid agreement selection.");
                }
            }
            else
            {
                MessageBox.Show("Please select an agreement.");
            }
        }

        private void AdminAgreements_Load(object sender, EventArgs e)
        {
           
        }
        private void PopulateListBoxWithAgreements()
        {
            HousingDbManager housingDbManager = new HousingDbManager();
            agreements = housingDbManager.GetAgreement2();
            var voteCounts = housingDbManager.GetVoteCounts(); 

            lbAgreements.DataSource = null;
            lbAgreements.Items.Clear();

            foreach (var agreement in agreements)
            {
                voteCounts.TryGetValue(agreement.AgreementId, out var counts);

                string status;
                if (agreement.AdminDecision.HasValue)
                {
                    status = agreement.AdminDecision.Value ? "Agreed" : "Disagreed";
                }
                else
                {
                    status = "Waiting";
                }

                string displayText = $"{agreement.AgreementName} - Agree: {counts.AgreeCount}, Disagree: {counts.DisagreeCount}, Status: {status}";
                lbAgreements.Items.Add(displayText);
            }

            lbAgreements.DisplayMember = "AgreementName";
        }


        


       



      



        private void button1_Click(object sender, EventArgs e)
        {
            SetAdminDecisionForSelectedAgreement(true);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SetAdminDecisionForSelectedAgreement(false);

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            adminpage.Show();
            this.Hide();
        }
    }
}
