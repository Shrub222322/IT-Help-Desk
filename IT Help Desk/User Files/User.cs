using System;
using System.Collections.Generic;
using System.Text;

namespace IT_Help_Desk
{
    public abstract class User
    {
        DBAccess dbAccess = new DBAccess();
        public User(string UserType)
        {
              this.UserType = dbAccess.PullRole();
             //setup this here using database
        }

        public string UserType { get; set; }

        public virtual bool isTechnician()
        {
            return false;
        }

        public virtual bool isAdmin()
        {
            return false;
        }

        public virtual string GetUserType()
        {
            return UserType;
        }



    }
}
