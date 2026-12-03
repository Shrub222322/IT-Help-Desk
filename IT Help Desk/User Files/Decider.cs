using System;
using System.Collections.Generic;
using System.Text;

namespace IT_Help_Desk.User_Files
{
    static internal class Decider
    {


        public static void Decide(string UserType)
        {
            if (UserType == "Admin")
            {
                Admin admin = new Admin(UserType);
                
                //Console.WriteLine("User is an Admin");
            }
            else if (UserType == "Tech")
            {
                Tech tech = new Tech(UserType);
                AdminForm techform = new AdminForm();
                techform.Show();
                ///Console.WriteLine("User is a Technician");
            }
            else if (UserType == "Employee")
            {
                Employee employee = new Employee(UserType);
                TicketForm EmployeeForm = new TicketForm();
                EmployeeForm.Show();
               
            }
            else
            {
                return;
            }
        }





    }
}
