using System;

namespace Proyecto8_Banco
{
    internal class Program
    {
        static ColaPrioridad cola = new ColaPrioridad();
        static int contadorTurnos = 1;

        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("==== BANCO ====");
                Console.WriteLine("1. Registrar cliente (Insertar)");
                Console.WriteLine("2. Atender siguiente cliente");
                Console.WriteLine("3. Mostrar clientes en espera");
                Console.WriteLine("0. Salir");
                Console.Write("Opcion: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre del cliente: ");
                        string nombre = Console.ReadLine();

                        Console.Write("Prioridad (1 = Alta, 2 = Media, 3 = Baja): ");
                        int prioridad = int.Parse(Console.ReadLine());

                        Cliente nuevo = new Cliente(contadorTurnos, nombre, prioridad);
                        cola.Insetar(nuevo);

                        Console.WriteLine($"Cliente agregado con el turno #{contadorTurnos}");
                        contadorTurnos++;
                        Console.ReadKey();
                        break;

                    case 2:
                        Cliente atendido = cola.Atender();

                        if (atendido != null)
                        {
                            Console.WriteLine("Atendiendo a: " + atendido.ToString());
                        }
                        else
                        {
                            Console.WriteLine("No hay clientes en espera.");
                        }
                        Console.ReadKey();
                        break;

                    case 3:
                        Console.WriteLine("\n--- Clientes en la fila ---");
                        cola.Mostrar();
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }
    }
}