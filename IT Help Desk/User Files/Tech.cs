using System;
using System.Collections.Generic;
using System.Text;

namespace IT_Help_Desk
{
    internal class Tech : Employee
    {
        public Tech(string UserType) : base(UserType)
        {
        }

       
        public override bool isTechnician()
        {
            return true;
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
