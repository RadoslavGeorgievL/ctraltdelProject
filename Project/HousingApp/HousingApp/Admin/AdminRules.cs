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

namespace HousingApp
{
    public partial class AdminRules : Form
    {
        private Form frmAdminpage;
        public AdminRules(Form parent)
        {
            InitializeComponent();
            this.frmAdminpage = parent;
        }
        private void AdminRules_Load(object sender, EventArgs e)
        {
            PopulateListBox();
        }
        private void PopulateListBox()
        {
            lstbRules.Items.Clear();
            lstbRules.Items.Insert(0, "ID------Name------");

            HousingDbManager housingDbManager = new HousingDbManager();
            List<Rule> rule = housingDbManager.GetRules();

            foreach (Rule rules in rule)
            {
                lstbRules.Items.Add($"{rules.RuleId} {rules.Name}"); // Display the username
            }
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstbRules.SelectedIndex > 0)
            {
                string selectedRule = lstbRules.SelectedItem.ToString();
                string[] parts = selectedRule.Split(' ');

                if (int.TryParse(parts[0], out int selectedId))
                {
                    HousingDbManager housingDbManager = new HousingDbManager();
                    // Retrieve user details based on the selected ID
                    Rule Rule = housingDbManager.GetRuleById(selectedId);

                    // Display the user details in TextBoxes
                    txtbTitle.Text = Rule.Name;
                    rchtxtbDescription.Text = Rule.Description;
                    dateTimePicker1.Value = Rule.Daterule;
                   
                    

                }
            }
            else
            {
                MessageBox.Show("Please select rule to edit.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HousingDbManager housingDbManager = new HousingDbManager();
            housingDbManager.AddRule(txtbTitle.Text, rchtxtbDescription.Text, dateTimePicker1.Value);
            PopulateListBox();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            HousingDbManager housingDbManager=new HousingDbManager();
            if (lstbRules.SelectedIndex > 0) // Check if an item is selected
            {
                string selectedRule = lstbRules.SelectedItem.ToString();
                // Split the selected string to extract the ID part
                string[] parts = selectedRule.Split(' ');

                if (int.TryParse(parts[0], out int selectedId))
                {
                    housingDbManager.EditRule(selectedId, txtbTitle.Text, rchtxtbDescription.Text, dateTimePicker1.Value);
                    // After deletion, you might want to update the list to reflect the changes
                    PopulateListBox();// Call the timer tick event to refresh the ListBox
                }
            }
            else
            {
                MessageBox.Show("Please select a rule to edit!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            HousingDbManager housingDbManager = new HousingDbManager();
            if (lstbRules.SelectedIndex > 0) // Check if an item is selected
            {
                string selectedRule = lstbRules.SelectedItem.ToString();
                // Split the selected string to extract the ID part
                string[] parts = selectedRule.Split(' ');

                if (int.TryParse(parts[0], out int selectedId))
                {
                    housingDbManager.DeleteRule(selectedId);
                    // After deletion, you might want to update the list to reflect the changes
                    PopulateListBox();// Call the timer tick event to refresh the ListBox
                }
            }
            else
            {
                MessageBox.Show("Please select a rule to delete!");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmAdminpage.Show();
        }
    }
}
