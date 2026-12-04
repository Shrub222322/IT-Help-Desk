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
            EmployeeList = DBAccess.AllUsers(EmployeeList);
            listBox1.Items.Clear();
            foreach (Employee emp in EmployeeList)
            {
                listBox1.Items.Add(emp.Username + " - " + DBAccess.PullName(emp.Username) + " - " + emp.GetUserType()); // gives us real name ane role

            }


        }

        private void useradd_Load(object sender, EventArgs e)
        {

            RefreshPOSListbox();

        }
    }
}
