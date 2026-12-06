using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace IT_Help_Desk
{
    public partial class useradd : Form
    {
        public useradd()
        {
            InitializeComponent();
        }

        DBAccess DBAccess = new DBAccess();

        List<Employee> EmployeeList = new List<Employee>();
        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void RefreshPOSListbox()
        {
            listBox1.Items.Clear();
            EmployeeList.Clear(); // fixes duplicates
            EmployeeList = DBAccess.AllUsers(EmployeeList);
            foreach (Employee emp in EmployeeList)
            {
                listBox1.Items.Add(emp.Username + " - " + DBAccess.PullName(emp.Username) + " - " + emp.GetUserType()); // gives us real name ane role

            }


        }

        private void useradd_Load(object sender, EventArgs e)
        {

            RefreshPOSListbox();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // textBox1.Text // Username
            // textBox2.Text // Password
            // textBox3.Text // Real Name
            // comboBox1.Text // Role

            PasswordHashing pass = new PasswordHashing();
            pass.PasswordHashAndStore(textBox1.Text, textBox2.Text, comboBox1.Text, textBox4.Text);
            RefreshPOSListbox();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                string selectedUser = listBox1.SelectedItem.ToString().Split('-')[0].Trim(); // Get the username from the selected item
                DialogResult result = MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    DBAccess.DeleteUser(selectedUser);
                    RefreshPOSListbox();
                }
                
            }
            else
            {
                MessageBox.Show("Please select a user to delete.");
            }


        }
    }
}
