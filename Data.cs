using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CajeroLite3.Models;

namespace CajeroLite3.Services
{
    public class Data
    {
        private readonly List<User> users = new List<User>();
        public List<User> Users => users;

        public bool UserExist(string userDocument)
        {
            return users.Any(u => u.UserDocument.Equals(userDocument, System.StringComparison.OrdinalIgnoreCase));
        }

        public bool RegisterUser(string userName, string userDocument, int userPin)
        {
            if (UserExist(userDocument))
                return false;
            users.Add(new User(userName, userDocument, userPin));

            return true;
        }

        public bool ValidatePin(string userDocument, int userPin)
        {
            var user = users.FirstOrDefault(u =>
                u.UserDocument.Equals(userDocument, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                Console.WriteLine("El usuario no existe.");
                return false;
            }

            if (user.UserPin != userPin)
            {
                Console.WriteLine("PIN incorrecto.");
                return false;
            }

            Console.WriteLine("PIN verificado correctamente.");
            return true;
        }
    }
}
