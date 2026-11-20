using System;
using System.Collections.Generic;
using System.Text;

namespace IT_Help_Desk
{
    internal class Employee : User
    {

        public Employee(string UserType) : base(UserType)
        {


        }
        public override bool isTechnician()
        {
            return false;
        }

        public override bool isAdmin()
        {
            return false;
        }

        public override string GetUserType()
        {
            return this.UserType;
        }
    
    }
}
