using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Text.Encodings;

namespace IT_Help_Desk
{
    internal class PasswordHashing
    {
        public void PasswordHashAndStore(string Username, string password, string UserType, string Name)
        {
            using (var deriveBytes = new Rfc2898DeriveBytes(password, 32))
            {
                byte[] salt = deriveBytes.Salt;
                byte[] key = deriveBytes.GetBytes(32);

                string encodedSalt = Convert.ToBase64String(salt);
                string encodedKey = Convert.ToBase64String(key);

				DBAccess dbAccess = new DBAccess();
				dbAccess.AddUser(Username, encodedKey, encodedSalt, UserType,Name);
			}
        }
        public bool ValidateUser(string username, string password)
        {
			DBAccess dbAccess = new DBAccess();
			string key = dbAccess.GetKey(username);
			string salt = dbAccess.GetSalt(username);
			if (key == null || salt == null)
            {
                return false;
            }

            byte[] byteSalt = Convert.FromBase64String(salt);
            byte[] byteKey = Convert.FromBase64String(key);
            using (var deriveBytes = new Rfc2898DeriveBytes(password, byteSalt))
            {
                byte[] newKey = deriveBytes.GetBytes(32);

                if (newKey.SequenceEqual(byteKey))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
    }
}
