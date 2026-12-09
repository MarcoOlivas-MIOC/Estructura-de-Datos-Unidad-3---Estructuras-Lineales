using System;

namespace Proyecto6_Tareas
{
    internal class Program
    {
        static ListaDoble listaTareas = new ListaDoble();
        static int contadorId = 1;

        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("==== ADMINISTRADOR DE TAREAS ====");
                Console.WriteLine("1. Agregar tarea");
                Console.WriteLine("2. Buscar tarea por ID");
                Console.WriteLine("3. Completar tarea");
                Console.WriteLine("4. Eliminar tarea");
                Console.WriteLine("5. Mostrar todas las tareas");
                Console.WriteLine("6. Mostrar tareas (más recientes primero)");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = -1; // Fuerza entrada al caso default
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Descripción de la tarea: ");
                        string descripcion = Console.ReadLine();

                        Tarea nueva = new Tarea(contadorId, descripcion);
                        listaTareas.Insertar(nueva);

                        Console.WriteLine($"Tarea agregada con ID #{contadorId}");
                        contadorId++;
                        Pausar();
                        break;

                    case 2:
                        int idBuscar = LeerEntero("Ingresa el ID a buscar: ");
                        Tarea encontrada = listaTareas.Buscar(idBuscar);

                        if (encontrada != null)
                            Console.WriteLine("Tarea encontrada: " + encontrada);
                        else
                            Console.WriteLine("No se encontró ninguna tarea con ese ID.");
                        Pausar();
                        break;

                    case 3:
                        int idCompletar = LeerEntero("Ingresa el ID de la tarea completada: ");
                        Tarea tareaCompletar = listaTareas.Buscar(idCompletar);

                        if (tareaCompletar != null)
                        {
                            tareaCompletar.Estado = "Completada";
                            Console.WriteLine("Estado actualizado: " + tareaCompletar);
                        }
                        else
                        {
                            Console.WriteLine("No se encontró ninguna tarea con ese ID.");
                        }
                        Pausar();
                        break;

                    case 4:
                        int idEliminar = LeerEntero("Ingresa el ID de la tarea a eliminar: ");
                        if (listaTareas.Eliminar(idEliminar))
                            Console.WriteLine("Tarea eliminada correctamente.");
                        else
                            Console.WriteLine("No se encontró ninguna tarea con ese ID.");
                        Pausar();
                        break;

                    case 5:
                        Console.WriteLine("\n--- Lista de Tareas ---");
                        listaTareas.Mostrar();
                        Pausar();
                        break;

                    case 6:
                        Console.WriteLine("\n--- Lista de Tareas (Inverso) ---");
                        listaTareas.MostrarInverso();
                        Pausar();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intenta de nuevo.");
                        Pausar();
                        break;
                }

            } while (opcion != 0);
        }

        static int LeerEntero(string mensaje)
        {
            int numero;
            Console.Write(mensaje);
            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Entrada inválida. Ingresa un número válido: ");
            }
            return numero;
        }

        static void Pausar()
        {
            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}