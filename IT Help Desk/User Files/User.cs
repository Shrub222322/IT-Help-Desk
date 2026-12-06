using System;
using System.Collections.Generic;
using System.Text;

namespace IT_Help_Desk
{
    public abstract class User
    {
        DBAccess dbAccess = new DBAccess();
        public User(string UserName)
        {
            this.Username = UserName;
            //string usertypePulled = dbAccess.PullRole(UserName);
            this.UserType = dbAccess.PullRole(UserName);

            //setup this here using database
        }

        public string UserType { get; set; }
        public string Username { get; set; }

        public virtual string GetUserType()
        {
            return UserType;
        }
        public virtual string GetUsersRealName()
        {
           return dbAccess.PullName(Username);
        }


    }
}
