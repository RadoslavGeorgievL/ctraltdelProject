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
    public partial class AgreeementsUser : Form
    {
        private List<Agreements> agreements = new List<Agreements>();
        private int currentID;
        private Form backk;

        public AgreeementsUser(Form parent,int currentID)
        {
            InitializeComponent();
            this.currentID = currentID;
            this.backk = parent;
        }

        private void btnCreateAgreement_Click(object sender, EventArgs e)
        {
            HousingDbManager housingDbManager = new HousingDbManager();
            housingDbManager.AddAggrement(tbAgreementName.Text, rtAgreementdis.Text, DateTime.Now);
            PopulateListBoxWithAgreements();
        }
        private void PopulateListBoxWithAgreements()
        {
            HousingDbManager housingDbManager = new HousingDbManager();
            agreements = housingDbManager.GetAgreementWithStatus();
            var voteCounts = housingDbManager.GetVoteCounts();

            lbAgreements.DataSource = agreements;
            lbAgreements.DisplayMember = "DisplayText";
            lbAgreements.ValueMember = "AgreementId";
        }








        private void AgreeementsUser_Load(object sender, EventArgs e)
        {
            PopulateListBoxWithAgreements();
        }

        private void btnAgree_Click(object sender, EventArgs e)
        {
            if (lbAgreements.SelectedItem != null)
            {
                var selectedAgreement = (Agreements)lbAgreements.SelectedItem;
                int agreementId = selectedAgreement.AgreementId;
                int personId = currentID;

                HousingDbManager housingDbManager = new HousingDbManager();
                housingDbManager.AddVote(personId, agreementId, true);
                PopulateListBoxWithAgreements();

            }
            else
            {
                MessageBox.Show("Please select an agreement to vote on.");
            }
        }

        private void btnDisagree_Click(object sender, EventArgs e)
        {
            if (lbAgreements.SelectedItem != null)
            {
                var selectedAgreement = (Agreements)lbAgreements.SelectedItem;
                int agreementId = selectedAgreement.AgreementId;
                int personId = currentID;

                HousingDbManager housingDbManager = new HousingDbManager();
                housingDbManager.AddVote(personId, agreementId, false);
                PopulateListBoxWithAgreements();

            }
            else
            {
                MessageBox.Show("Please select an agreement to vote on.");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            backk.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
