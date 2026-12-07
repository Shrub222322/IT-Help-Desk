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
            //DeleteTicketButton.Visible = true;
            DeleteTicketButton.Visible = true;
            button3.Visible = PassableEmployee.isAdmin();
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
            if (listBox1.SelectedIndex != -1)
            {
                try
                {
                    int ticketId = Convert.ToInt32(listBox1.SelectedValue);

                    DBAccess db = new DBAccess();
                    db.UpdateTicketStatus(ticketId, "Closed");

                    UpdateTicketLists();

                    MessageBox.Show("Ticket successfully closed.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error closing ticket: " + ex.Message);
                }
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
            if (listBox1.SelectedIndex == -1 && listBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a ticket to delete.");
                return;
            }


            if (listBox1.SelectedIndex != -1)
            { // open ticket selected
                MessageBox.Show("You cannot delete an open ticket. Please select a closed ticket to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this ticket?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                if (listBox1.SelectedIndex != -1)
                {
                    listBox1.SelectedIndex = -1;
                }
                else if (listBox2.SelectedIndex != -1)
                {
                    listBox2.SelectedIndex = -1;
                }
                return;
            }
            int ticketId;

            if (listBox1.SelectedIndex != -1)
            {
                ticketId = Convert.ToInt32(listBox1.SelectedValue);
            }
            else
            {
                ticketId = Convert.ToInt32(listBox2.SelectedValue);
            }

            DBAccess db = new DBAccess();
            db.DeleteTicket(ticketId);

            UpdateTicketLists();

            MessageBox.Show("Ticket successfully deleted.");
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

        private void button3_Click(object sender, EventArgs e)
        {
            useradd Userform = new useradd();
            Userform.Show();

        }

        private void AdminForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }


        private string radiobuttonsChecked()
        {
            if (radioButton1.Checked)
            {
                return radioButton1.Text;
            }
            else if (radioButton2.Checked)
            {
                return radioButton2.Text;
            }
            else if (radioButton3.Checked)
            {
                return radioButton3.Text;
            }
            else if (radioButton4.Checked)
            {
                return radioButton4.Text;
            }
            else
                return string.Empty;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                int ticketId = Convert.ToInt32(listBox1.SelectedValue);
                DBAccess db = new DBAccess();
                if (radiobuttonsChecked() != string.Empty)
                {
                    db.UpdateTicketSeverity(ticketId, radiobuttonsChecked());
                    UpdateTicketLists();
                    MessageBox.Show("Ticket severity updated successfully.");
                }

                else
                {
                    MessageBox.Show("Please select a severity level.");
                }
            }
            else if (listBox2.SelectedIndex != -1)
            {
                int ticketId = Convert.ToInt32(listBox2.SelectedValue);
                DBAccess db = new DBAccess();
                if (radiobuttonsChecked() != string.Empty)
                {
                    db.UpdateTicketSeverity(ticketId, radiobuttonsChecked());
                    UpdateTicketLists();
                    MessageBox.Show("Ticket severity updated successfully.");
                }
                else
                {
                    MessageBox.Show("Please select a severity level.");
                }
            }
            else
            {
                MessageBox.Show("Please select a ticket to view details.");
            }
        }

        private void listBox1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                int ticketId = Convert.ToInt32(listBox1.SelectedValue);
                DBAccess db = new DBAccess();
                string details = db.GetTicketDetails(ticketId);
                MessageBox.Show(details, "Ticket Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void listBox2_MouseDoubleClick(object sender, MouseEventArgs e)
        {

            if (listBox2.SelectedIndex != -1)
            {
                int ticketId = Convert.ToInt32(listBox2.SelectedValue);
                DBAccess db = new DBAccess();
                string details = db.GetTicketDetails(ticketId);
                string? timetaken = null;
                if (db.TotalTicketElaspedTime(ticketId)?.TotalHours < 1)
                {
                    timetaken = db.TotalTicketElaspedTime(ticketId)?.TotalMinutes.ToString("F0") + " minutes";
                }
                else
                    timetaken = db.TotalTicketElaspedTime(ticketId)?.TotalHours.ToString("F0") + " hours";
                string message = "Ticket Details:\n\n" + details + "\n\n" + "Time Taken: " + timetaken;
                MessageBox.Show(message, "Ticket Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BTN_signout_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }
    }
}
