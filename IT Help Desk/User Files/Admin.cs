using System;
using System.Collections.Generic;
using System.Text;

namespace IT_Help_Desk
{
    internal class Admin : Employee
    {
        public Admin(string UserType) : base(UserType)
        {


        }
        
        public override bool isTechnician()
        {
            return false;
        }
        public override bool isAdmin()
        {
            return true;
        }
        public override string GetUserType()
        {
            return this.UserType;
        }
    }
}
