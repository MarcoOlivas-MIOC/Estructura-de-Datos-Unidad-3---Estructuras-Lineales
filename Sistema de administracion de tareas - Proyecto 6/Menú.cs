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
                Console.WriteLine("4. Mostrar todas las tareas");
                Console.WriteLine("0. Salir");
                Console.Write("Opcion: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Descripcion de la tarea: ");
                        string descripcion = Console.ReadLine();

                        Tarea nueva = new Tarea(contadorId, descripcion);
                        listaTareas.Insertar(nueva);

                        Console.WriteLine($"Tarea agregada con ID #{contadorId}");
                        contadorId++;
                        Console.ReadKey();
                        break;

                    case 2:
                        Console.Write("Ingresa el ID a buscar: ");
                        int idBuscar = int.Parse(Console.ReadLine());

                        Tarea encontrada = listaTareas.Buscar(idBuscar);

                        if (encontrada != null)
                        {
                            Console.WriteLine("Tarea encontrada: " + encontrada.ToString());
                        }
                        else
                        {
                            Console.WriteLine("No se encontro ninguna tarea con ese ID.");
                        }
                        Console.ReadKey();
                        break;

                    case 3:
                        Console.Write("Ingresa el ID de la tarea completada: ");
                        int idCompletar = int.Parse(Console.ReadLine());

                        Tarea tareaCompletar = listaTareas.Buscar(idCompletar);

                        if (tareaCompletar != null)
                        {
                            tareaCompletar.Estado = "Completada";
                            Console.WriteLine("Estado actualizado: " + tareaCompletar.ToString());
                        }
                        else
                        {
                            Console.WriteLine("No se encontro ninguna tarea con ese ID.");
                        }
                        Console.ReadKey();
                        break;

                    case 4:
                        Console.WriteLine("\n--- Lista de Tareas ---");
                        listaTareas.Mostrar();
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }
    }
}