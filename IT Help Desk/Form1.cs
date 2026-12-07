using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace IT_Help_Desk
{
    public partial class TicketForm : Form
    {
        private Employee PassableEmployee;
        public TicketForm(Employee ActiveEmployee)
        {

            InitializeComponent();
            PassableEmployee = ActiveEmployee;
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("For further assistance, please contact:" + Environment.NewLine + "IT Helpdesk - 248-434-5508, helpdeskit@remn.org");
        }




        private void TicketForm_Load(object sender, EventArgs e)
        {
            //MessageBox.Show("Welcome " + PassableEmployee.GetUserType() + " " + PassableEmployee.GetUsersRealName());
            DBAccess db = new DBAccess();
            db.showMessage(PassableEmployee);
            comboTicketType.DataSource =

         Enum.GetValues(typeof(TicketType));

            comboBox1.DataSource =
                Enum.GetValues(typeof(TicketPriority));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show(
                    "Please enter a description of the problem.",
                    "Missing Description",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                DBAccess db = new DBAccess();

                string description = textBox3.Text;

                if (comboTicketType.SelectedItem == null)
                {
                    MessageBox.Show("Please select a ticket type.");
                    return;
                }

                string ticketType = comboTicketType.SelectedItem.ToString() ?? "";
                if (comboBox1.SelectedItem == null)
                {
                    MessageBox.Show("Please select a ticket severity.");
                    return;
                }
                string ticketSeverity = comboBox1.SelectedItem.ToString() ?? "";

                db.AddTicket(description, ticketType, ticketSeverity);

                MessageBox.Show(
                    "Ticket submitted successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                textBox3.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error submitting ticket: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TicketForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void BTN_signout_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }
    }
}
