using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CajeroLite3.Services;

namespace CajeroLite3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var program = new Program();
            program.Start();
        }

        void Start()
        {
            var system = new Data();
            var util = new Utilities();
            var operation = new Operations(system);

            IO.ShowHeader("-- Registro de Usuario --");
            string userName = IO.ReadString(" Ingresa tu nombre:");
            string userDocument = IO.ReadString("Ingresa tu documento:");
            int userPin = IO.ReadPin("Ingresa tu PIN:");

            if (system.RegisterUser(userName, userDocument, userPin))
                IO.ShowMessage("Usuario registrado correctamente.");
            else
                IO.ShowMessage("El usuario ya se encuentra registrado.", true);

            IO.ShowHeader("Verificación de acceso:");
            string loginDocument = IO.ReadString("Ingresa tu documento:");
            int loginPin = IO.ReadPin("Ingresa tu PIN:");

            if (system.ValidatePin(loginDocument, loginPin))
            {
                IO.ShowMessage("Acceso concedido.");
                ShowMainMenu(system, util, operation, loginDocument);
            }
            else
            {
                IO.ShowMessage("Acceso denegado.", true);
            }
        }

        private void ShowMainMenu(Data system, Utilities util, Operations operation, string loginDocument)
        {
            string opcion;

            do
            {
                IO.ShowHeader("Menú Principal");

                decimal balance = operation.GetBalance(loginDocument);
                IO.ShowMessage($"Tu saldo actual es: {balance:C}");

                Console.WriteLine("1 = Depositar");
                Console.WriteLine("2 = Retirar");
                Console.WriteLine("3 = Salir");

                opcion = IO.ReadString("Selecciona una opción:");

                if (opcion == "1" || opcion == "2")
                {
                    decimal amount = IO.ReadDecimal("Ingresa el monto:");

                    if (!util.IsValidAmount(amount))
                    {
                        IO.ShowMessage("Operación cancelada por monto inválido.", true);
                        IO.Pause();
                        continue;
                    }

                    if (opcion == "1")
                        operation.UpdateBalance(loginDocument, amount);
                    else
                        operation.UpdateBalance(loginDocument, -amount);

                    IO.ShowMessage("Operación realizada.");
                    IO.Pause();
                }
                else if (opcion == "3")
                {
                    IO.ShowMessage("Saliendo del cajero...");
                    IO.Pause();
                }
                else
                {
                    IO.ShowMessage("Opción no válida.", true);
                    IO.Pause();
                }

            } while (opcion != "3");
        }

    }
}
