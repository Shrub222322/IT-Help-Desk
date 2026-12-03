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

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
