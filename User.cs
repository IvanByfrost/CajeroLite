using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajeroLite3.Models
{
    public class User
    {
        public string UserName { get; set; }
        public string UserDocument { get; set; }
        public int UserPin { get; set; }
        public decimal Balance { get; set; } = 0;

        public User(string userName, string userDocument, int userPin)
        {
            UserName = userName;
            UserDocument = userDocument;
            UserPin = userPin;
        }
    }
}
