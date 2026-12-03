using System;
using System.Collections.Generic;
using System.Text;

namespace IT_Help_Desk.User_Files
{
    static internal class Decider
    {


        public static void Decide(string UserType, string username)
        {
            if (UserType == "Admin")
            {
                Admin admin = new Admin(username);
                AdminForm adminform = new AdminForm(admin);
                adminform.Show();
                //Console.WriteLine("User is an Admin");
            }
            else if (UserType == "Tech")
            {
                Tech tech = new Tech(username);
                AdminForm techform = new AdminForm(tech);
                techform.Show();
                ///Console.WriteLine("User is a Technician");
            }
            else if (UserType == "Employee")
            {
                Employee employee = new Employee(username);
                TicketForm EmployeeForm = new TicketForm(employee);
                EmployeeForm.Show();
               
            }
            else
            {
                return;
            }
        }





    }
}
