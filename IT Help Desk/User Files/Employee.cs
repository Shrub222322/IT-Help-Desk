using System;
using System.Collections.Generic;
using System.Text;

namespace IT_Help_Desk
{
    public class Employee : User
    {

        public Employee(string UserType) : base(UserType)
        {


        }
        public virtual bool isTechnician()
        {
            return false;
        }

        public virtual bool isAdmin()
        {
            return false;
        }

        public override string GetUserType()
        {
            return this.UserType;
        }
    
    }
}
