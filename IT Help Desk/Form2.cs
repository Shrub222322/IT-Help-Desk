using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace IT_Help_Desk
{
    public partial class AdminForm : Form
    {

        bool clickedlistbox1 = false;
        bool clickedlistbox2 = false;
        private Employee PassableEmployee;
        public AdminForm(Employee ActiveEmp)
        {
            InitializeComponent();
            PassableEmployee = ActiveEmp;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Welcome " + PassableEmployee.GetUserType() + " " + PassableEmployee.GetUsersRealName());
            DeleteTicketButton.Visible = PassableEmployee.isAdmin();

			UpdateTicketLists();
		}

		private void UpdateTicketLists()
		{
			DBAccess db = new DBAccess();

			listBox1.DataSource = null;
			listBox2.DataSource = null;

			listBox1.DataSource = db.GetTicketsByStatus("Open");
			listBox1.DisplayMember = "DisplayText";
			listBox1.ValueMember = "TicketId";

			listBox2.DataSource = db.GetTicketsByStatus("Closed");
			listBox2.DisplayMember = "DisplayText";
			listBox2.ValueMember = "TicketId";
		}

		private void button1_Click(object sender, EventArgs e)
        {
            // listbox 2 is closed tickets

            if (listBox1.SelectedIndex != -1)
            {
                // add these to the closed tickets listbox
            }
            else if (listBox2.SelectedIndex != -1)
            {
                MessageBox.Show("This ticket is already closed.");
            }
            else
            {
                MessageBox.Show("Please select a ticket to move.");
            }
        }

        private void ListBoxSelectedTicketHandler(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1 && !clickedlistbox2)
            {
                listBox2.SelectedIndex = -1;
            }
            else if (listBox2.SelectedIndex != -1 && !clickedlistbox1)
            {
                listBox1.SelectedIndex = -1;
            }
        }

        private void DeleteTicketButton_Click(object sender, EventArgs e)
        {

            if (listBox1.SelectedIndex != -1)
            {
                // delete open ticket here
               
            }
            else if (listBox2.SelectedIndex != -1)
            {
               // delete closed ticket here
                
            }
            else
            {
                MessageBox.Show("Please select a ticket to delete.");
            }

        }

        private void listBox2_MouseClick(object sender, MouseEventArgs e)
        {
            clickedlistbox2 = true;
            clickedlistbox1 = false;
        }

        private void listBox1_MouseClick(object sender, MouseEventArgs e)
        {
            clickedlistbox1 = true;
            clickedlistbox2 = false;
        

        }
    }
}
