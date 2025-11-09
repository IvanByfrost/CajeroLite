using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CajeroLite3.Services
{
    public class IO
    {
        public static void ShowMessage(string message, bool isError = false)
        {
            if (isError)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }

            Console.WriteLine(message);
            Console.ResetColor(); // restablece color por defecto
        }

        public static string ReadString(string prompt, int maxRetries = 3)
        {
            int attempts = 0;

            while (attempts < maxRetries)
            {
                Console.WriteLine(prompt);
                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("Entrada inválida. Intenta de nuevo.");
                attempts++;
            }

            Console.WriteLine("Se superó el número de intentos permitidos.");
            return null; // o puedes lanzar excepción si quieres
        }

        // Captura número entero con reintentos
        public static int ReadInt(string prompt, int maxRetries = 3)
        {
            int attempts = 0;

            while (attempts < maxRetries)
            {
                Console.WriteLine(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                Console.WriteLine("Entrada inválida. Ingresa solo números.");
                attempts++;
            }

            Console.WriteLine("Se superó el número de intentos permitidos.");
            return 0; // valor por defecto o lanzar excepción
        }

        // Captura número decimal con reintentos
        public static decimal ReadDecimal(string prompt, int maxRetries = 3)
        {
            int attempts = 0;

            while (attempts < maxRetries)
            {
                Console.WriteLine(prompt);
                if (decimal.TryParse(Console.ReadLine(), out decimal value))
                    return value;

                Console.WriteLine("Entrada inválida. Ingresa un número válido.");
                attempts++;
            }

            Console.WriteLine("Se superó el número de intentos permitidos.");
            return 0; // valor por defecto
        }

        public static string ReadSecret(string prompt)
        {
            Console.Write(prompt);
            var sb = new StringBuilder();
            ConsoleKeyInfo key;
            while ((key = Console.ReadKey(true)).Key != ConsoleKey.Enter)
            {
                if (key.Key == ConsoleKey.Backspace && sb.Length > 0)
                {
                    sb.Length--;
                    continue;
                }

                if (!char.IsControl(key.KeyChar))
                    sb.Append(key.KeyChar);
            }
            Console.WriteLine();
            return sb.ToString();
        }

        public static int ReadPin(string prompt, int maxRetries = 3)
        {
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                string input = ReadSecret(prompt);
                if (int.TryParse(input, out int pin))
                    return pin;
                Console.WriteLine("PIN inválido. Ingresa solo números.");
            }

            throw new InvalidOperationException("Se superó el número de intentos para ingresar el PIN.");
        }

        public static void ShowHeader(string title)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan; // color del encabezado
            Console.WriteLine("===================================");
            Console.WriteLine($"        {title}");
            Console.WriteLine("===================================");
            Console.ResetColor();
        }

        public static void Pause(string message = "Presiona cualquier tecla para continuar...")
        {
            Console.WriteLine();
            Console.WriteLine(message);
            Console.ReadKey(true);
        }
    }
}
