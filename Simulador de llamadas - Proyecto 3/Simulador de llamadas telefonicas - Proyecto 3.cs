using System;

namespace Proyecto3_Llamadas
{
    internal class Program
    {
        static Pila llamadas = new Pila();

        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=== SIMULADOR DE LLAMADAS ===");
                Console.WriteLine("1. Registrar llamada");
                Console.WriteLine("2. Atender / Finalizar última llamada");
                Console.WriteLine("3. Mostrar historial / Llamadas activas");
                Console.WriteLine("4. Recuperar última llamada");
                Console.WriteLine("5. Buscar llamada");
                Console.WriteLine("6. Eliminar llamada");
                Console.WriteLine("7. Registrar llamada de cliente");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");

                
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = -1;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Número o motivo de la llamada: ");
                        string entrada = Console.ReadLine();
                        if (llamadas.Apilar(entrada))
                            Console.WriteLine("Llamada registrada.");
                        else
                            Console.WriteLine("Error: El dato no puede estar vacío.");
                        Pausar();
                        break;

                    case 2:
                        string llamada = llamadas.Desapilar();
                        Console.WriteLine(
                            llamada == null
                            ? "No existen llamadas pendientes."
                            : $"Atendiendo / Finalizando: {llamada}");
                        Pausar();
                        break;

                    case 3:
                        Console.WriteLine("\n--- Pila de llamadas (más reciente arriba) ---");
                        llamadas.Mostrar();
                        Pausar();
                        break;

                    case 4:
                        string ultima = llamadas.RecuperarUltimaLlamada();
                        Console.WriteLine(
                            ultima == null
                            ? "No existen llamadas."
                            : $"Última llamada en espera: {ultima}");
                        Pausar();
                        break;

                    case 5:
                        Console.Write("Llamada o cliente a buscar: ");
                        string buscar = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(buscar))
                        {
                            Console.WriteLine("Debe ingresar un término de búsqueda.");
                        }
                        else
                        {
                            bool encontrada = llamadas.BuscarLlamada(buscar);
                            Console.WriteLine(encontrada ? "Llamada encontrada." : "No se encontró.");
                        }
                        Pausar();
                        break;

                    case 6:
                        Console.Write("Llamada exacta a eliminar: ");
                        string eliminar = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(eliminar))
                        {
                            Console.WriteLine("Debe ingresar un dato válido.");
                        }
                        else
                        {
                            bool eliminada = llamadas.EliminarLlamada(eliminar);
                            Console.WriteLine(eliminada ? "Llamada eliminada." : "No se encontró.");
                        }
                        Pausar();
                        break;

                    case 7:
                        Console.Write("Nombre del cliente: ");
                        string cliente = Console.ReadLine();
                        if (llamadas.RegistrarCliente(cliente))
                            Console.WriteLine("Llamada de cliente registrada.");
                        else
                            Console.WriteLine("Error: El nombre del cliente no puede estar vacío.");
                        Pausar();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del simulador...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        Pausar();
                        break;
                }

            } while (opcion != 0);
        }

        static void Pausar()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}