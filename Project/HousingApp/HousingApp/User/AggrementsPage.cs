using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HousingApp.User
{
    public partial class AggrementsPage : Form
    {
        private List<Agreements> agreementsList = new List<Agreements>();
        private int selectedAgreementIndex = -1;




        public AggrementsPage()
        {
            InitializeComponent();
            PopulateListBoxWithAgreements();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Get the selected index
            selectedAgreementIndex = lbAgreements.SelectedIndex;

            Console.WriteLine($"Selected Index: {selectedAgreementIndex}");
        }


        private void RefreshAgreementsListBox(int selectedIndex)
        {
            // Check if selectedIndex is a valid index for lbAgreements.Items
            if (selectedIndex >= 0 && selectedIndex < lbAgreements.Items.Count)
            {
                Agreements agreementToUpdate = agreementsList[selectedIndex];

                // Display the counts next to each agreement
                lbAgreements.Items[selectedIndex] = $"{agreementToUpdate.AgreementId} {agreementToUpdate.AgreementName} - " +
                                                     $"Agreed: {agreementToUpdate.YesVotes} Disagreed: {agreementToUpdate.NoVotes}";
            }
        }



        private void PopulateListBoxWithAgreements()
        {
            lbAgreements.Items.Clear();
            HousingDbManager housingDbManager = new HousingDbManager();
            agreementsList = housingDbManager.GetAgreement();

            foreach (Agreements agree in agreementsList)
            {
                lbAgreements.Items.Add($"{agree.AgreementId} {agree.AgreementName} ");
            }
        }

        private void btaddagreement_Click(object sender, EventArgs e)
        {
            HousingDbManager housingDbManager = new HousingDbManager();
            housingDbManager.AddAggrement(tbAgreementName.Text,rtAgreementdis.Text,DateTime.Now);
            PopulateListBoxWithAgreements();
        }

        private void AggrementsPage_Load(object sender, EventArgs e)
        {

        }

        private void btYes_Click(object sender, EventArgs e)
{
    if (selectedAgreementIndex != -1 && selectedAgreementIndex < agreementsList.Count)
    {
        Agreements selectedAgreement = agreementsList[selectedAgreementIndex];

        Console.WriteLine($"Selected Agreement: {selectedAgreement.Agreement}");

        // Record the vote as agree
        selectedAgreement.CastVote(true);

        // Refresh the ListBox to show the updated vote counts
        RefreshAgreementsListBox(selectedAgreementIndex);

        // Send the agreement to the admin page (you may need to implement this)
        SendAgreementToAdmin(selectedAgreement);
    }
}

private void btNo_Click(object sender, EventArgs e)
{
    if (selectedAgreementIndex != -1 && selectedAgreementIndex < agreementsList.Count)
    {
        Agreements selectedAgreement = agreementsList[selectedAgreementIndex];

        Console.WriteLine($"Selected Agreement: {selectedAgreement.Agreement}");

        // Record the vote as disagree
        selectedAgreement.CastVote(false);

        // Refresh the ListBox to show the updated vote counts
        RefreshAgreementsListBox(selectedAgreementIndex);

        // Send the agreement to the admin page (you may need to implement this)
        SendAgreementToAdmin(selectedAgreement);
    }
}

        
        private void SendAgreementToAdmin(Agreements agreement)
        {
            // Implement the logic to send the agreement to the admin page.
            // This could involve passing the selected agreement to the admin page,
            // updating a shared data structure, or using events.
            // For now, you can simply print a message as an example.
            Console.WriteLine($"Agreement sent to admin: {agreement.AgreementId} - {agreement.AgreementName}");
        }
    }
}
