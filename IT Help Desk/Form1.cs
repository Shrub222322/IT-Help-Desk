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
		public TicketForm()
		{
			InitializeComponent();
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

			MessageBox.Show(
				"Ticket information is ready.",
				"Ticket",
				MessageBoxButtons.OK,
				MessageBoxIcon.Information);
		}
	}
}
