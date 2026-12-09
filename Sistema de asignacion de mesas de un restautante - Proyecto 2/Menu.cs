using System;

namespace Proyecto2_Restaurante
{
    internal class Program
    {
        static Cola espera = new Cola();

        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("===== RESTAURANTE =====");
                Console.WriteLine("1. Agregar cliente");
                Console.WriteLine("2. Asignar mesa");
                Console.WriteLine("3. Mostrar espera");
                Console.WriteLine("0. Salir");
                Console.Write("Ingrese una opción: ");

                // Evita que el programa falle si ingresan letras o presionan Enter vacío
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = -1;
                }

                switch (opcion)
                {
                    case 1:
                        Agregar();
                        break;
                    case 2:
                        AsignarMesa();
                        break;
                    case 3:
                        Console.WriteLine("\n--- Lista de Espera ---");
                        espera.Mostrar();
                        Console.WriteLine("\nPresione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para intentar de nuevo.");
                        Console.ReadKey();
                        break;
                }
            }
            while (opcion != 0);
        }

        static void Agregar()
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                Console.ReadKey();
                return;
            }

            Console.Write("Número de personas: ");
            if (!int.TryParse(Console.ReadLine(), out int personas) || personas <= 0)
            {
                Console.WriteLine("Por favor ingrese un número válido mayor a 0.");
                Console.ReadKey();
                return;
            }

            espera.Encolar(new Cliente(nombre, personas));

            Console.WriteLine("Cliente agregado exitosamente.");
            Console.ReadKey();
        }

        static void AsignarMesa()
        {
            Cliente cliente = espera.Desencolar();

            if (cliente == null)
                Console.WriteLine("No hay clientes en espera.");
            else
                Console.WriteLine($"Mesa asignada a: {cliente}");

            Console.ReadKey();
        }
    }
}