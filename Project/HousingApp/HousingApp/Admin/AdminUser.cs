using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace HousingApp
{
    public partial class AdminUser : Form
    {
        private Form frmAdminpage;
        public AdminUser(Form parent)
        {
            InitializeComponent();
            this.frmAdminpage = parent;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (lb_persons.SelectedIndex > 0)
            {
                string selectedUser = lb_persons.SelectedItem.ToString();
                string[] parts = selectedUser.Split(' ');

                if (int.TryParse(parts[0], out int selectedId))
                {
                    HousingDbManager housingDbManager = new HousingDbManager();
                    // Retrieve user details based on the selected ID
                    Person selectedPerson = housingDbManager.GetPersonById(selectedId);

                    // Display the user details in TextBoxes
                    textBox2.Text = selectedPerson.Username;
                    textBox3.Text = selectedPerson.Password; // Assuming Password is a TextBox
                    cb_Person_role.Text = selectedPerson.Role;
                    textBox5.Text = selectedPerson.Room;
                    textBox6.Text = selectedPerson.Age.ToString();

                }
            }
        }
        private void PopulateListBox()
        {
            lb_persons.Items.Clear();
            lb_persons.Items.Insert(0, "ID------Name------");

            HousingDbManager housingDbManager = new HousingDbManager();
            List<Person> users = housingDbManager.GetUsers();

            foreach (Person user in users)
            {
                lb_persons.Items.Add($"{user.Id} {user.Username}"); // Display the username
            }
        }
        

        private void AdminUser_Load(object sender, EventArgs e)
        {
           
            PopulateListBox();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            HousingDbManager housingDbManager = new HousingDbManager();
            housingDbManager.AddPerson(textBox2.Text, textBox3.Text, cb_Person_role.Text, textBox5.Text,Convert.ToInt32( textBox6.Text));
            PopulateListBox() ;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            HousingDbManager housingDbManager = new HousingDbManager();
            if (lb_persons.SelectedIndex > 0) // Check if an item is selected
            {
                string selectedUser = lb_persons.SelectedItem.ToString();
                // Split the selected string to extract the ID part
                string[] parts = selectedUser.Split(' ');

                if (int.TryParse(parts[0], out int selectedId))
                {
                    housingDbManager.DeleteUser(selectedId);
                    MessageBox.Show("Person deleted successfully!");
                    // After deletion, you might want to update the list to reflect the changes
                    PopulateListBox();// Call the timer tick event to refresh the ListBox
                }
            }
            else
            {
                MessageBox.Show("Please select a user to remove!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //bool isInteger = int.TryParse(textBox7.Text, out int result);

            
            HousingDbManager housingDbManager = new HousingDbManager();
            if (lb_persons.SelectedIndex > 0) // Check if an item is selected
            {
                string selectedUser = lb_persons.SelectedItem.ToString();
                // Split the selected string to extract the ID part
                string[] parts = selectedUser.Split(' ');

                if (int.TryParse(parts[0], out int selectedId))
                {
                    //if (isInteger)
                    //{
                        housingDbManager.EditSUser(selectedId, textBox2.Text, textBox3.Text, cb_Person_role.Text, textBox5.Text, Convert.ToInt32(textBox6.Text));
                        MessageBox.Show("Person's info edited successfully!");
                    //}
                    //else
                    //{
                    //    MessageBox.Show("Please add a valid agreement id!", "Missing Info");
                    //}
                    // After deletion, you might want to update the list to reflect the changes
                    PopulateListBox();// Call the timer tick event to refresh the ListBox
                }
            }
            else
            {
                MessageBox.Show("Please select a user to remove!");
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmAdminpage.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void cb_Person_role_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
