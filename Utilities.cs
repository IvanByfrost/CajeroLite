using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CajeroLite3.Services;
using CajeroLite3.Models;

namespace CajeroLite3.Services
{
    public class Utilities
    {
        public bool IsValidAmount(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("El monto debe ser mayor que cero.");
                return false;
            }

            if (amount > 1_000_000_000)
            {
                Console.WriteLine("El monto excede el límite permitido.");
                return false;
            }

            return true;
        }

        public static void Pause()
        {
            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey();
        }

    }
}
