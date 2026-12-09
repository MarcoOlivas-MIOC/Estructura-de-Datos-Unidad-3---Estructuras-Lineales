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
                Console.Write("Opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = -1; // Fuerza el caso default si no es un número
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre del cliente: ");
                        string nombre = Console.ReadLine();

                        while (string.IsNullOrWhiteSpace(nombre))
                        {
                            Console.Write("El nombre no puede estar vacío. Intente de nuevo: ");
                            nombre = Console.ReadLine();
                        }

                        int prioridad;
                        Console.Write("Prioridad (1 = Alta, 2 = Media, 3 = Baja): ");
                        while (!int.TryParse(Console.ReadLine(), out prioridad) || prioridad < 1 || prioridad > 3)
                        {
                            Console.Write("Prioridad inválida. Ingrese 1, 2 o 3: ");
                        }

                        Cliente nuevo = new Cliente(contadorTurnos, nombre.Trim(), prioridad);
                        cola.Insertar(nuevo);

                        Console.WriteLine($"Cliente agregado con el turno #{contadorTurnos}");
                        contadorTurnos++;
                        Console.ReadKey();
                        break;

                    case 2:
                        Cliente atendido = cola.Atender();

                        if (atendido != null)
                        {
                            Console.WriteLine("Atendiendo a: " + atendido);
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

                    case 0:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar.");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }
    }
}