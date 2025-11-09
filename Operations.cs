using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CajeroLite3.Models;

namespace CajeroLite3.Services
{
    public class Operations
    {
        private readonly Data data;

        public Operations(Data data)
        {
            this.data = data;
        }

        public decimal GetBalance(string userDocument)
        {
            var user = data.Users.FirstOrDefault(u =>
                u.UserDocument.Equals(userDocument, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                Console.WriteLine("El usuario no existe.");
                return 0;
            }

            return user.Balance;
        }

        public bool UpdateBalance(string userDocument, decimal amount)
        {
            var user = data.Users.FirstOrDefault(u =>
                u.UserDocument.Equals(userDocument, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                Console.WriteLine("El usuario no existe.");
                return false;
            }

            decimal newBalance = user.Balance + amount;

            if (newBalance < 0)
            {
                Console.WriteLine("Fondos insuficientes.");
                return false;
            }

            user.Balance = newBalance;
            Console.WriteLine($"Saldo actualizado. Nuevo saldo: {user.Balance:C}");
            return true;
        }
    }
}
