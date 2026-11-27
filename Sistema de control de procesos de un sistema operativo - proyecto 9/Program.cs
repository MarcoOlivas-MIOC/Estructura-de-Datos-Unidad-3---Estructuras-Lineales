using System;
using System.Diagnostics;

namespace Proyecto9_Procesos
{
    internal class Program
    {
        static ListaProcesos todosProcesos = new ListaProcesos();
        static ColaProcesos colaListos = new ColaProcesos();
        static ColaProcesos colaBloqueados = new ColaProcesos();
        static int contadorPID = 1;

        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("=== CONTROL DE PROCESOS (SO) ===");
                Console.WriteLine("1. Crear proceso");
                Console.WriteLine("2. Eliminar proceso");
                Console.WriteLine("3. Ejecutar proceso");
                Console.WriteLine("4. Bloquear proceso");
                Console.WriteLine("5. Desbloquear proceso");
                Console.WriteLine("6. Mostrar procesos");
                Console.WriteLine("7. Buscar proceso");
                Console.WriteLine("8. Administrar cola de procesos (Rotar)");
                Console.WriteLine("0. Salir");
                Console.Write("Opcion: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre del proceso: ");
                        string nombre = Console.ReadLine();
                        Console.Write("Prioridad (1-10): ");
                        int prioridad = int.Parse(Console.ReadLine());
                        Console.Write("Tiempo de ejecucion (s): ");
                        int tiempo = int.Parse(Console.ReadLine());

                        Proceso nuevo = new Proceso(contadorPID++, nombre, prioridad, tiempo);
                        nuevo.Estado = "LISTO";
                        todosProcesos.Insertar(nuevo);
                        colaListos.Encolar(nuevo);
                        Console.WriteLine($"Proceso creado con PID {nuevo.PID} y puesto en LISTO.");
                        Console.ReadKey();
                        break;

                    case 2:
                        Console.Write("PID a eliminar: ");
                        int pidEliminar = int.Parse(Console.ReadLine());
                        colaListos.EliminarPorPID(pidEliminar);
                        colaBloqueados.EliminarPorPID(pidEliminar);
                        bool eliminado = todosProcesos.Eliminar(pidEliminar);
                        Console.WriteLine(eliminado ? "Proceso eliminado." : "Proceso no encontrado.");
                        Console.ReadKey();
                        break;

                    case 3:
                        Proceso aEjecutar = colaListos.Desencolar();
                        if (aEjecutar != null)
                        {
                            aEjecutar.Estado = "EJECUTANDO";
                            Console.WriteLine($"Ejecutando: {aEjecutar}");
                            aEjecutar.Estado = "TERMINADO";
                            Console.WriteLine($"Proceso {aEjecutar.Nombre} paso a TERMINADO.");
                        }
                        else
                        {
                            Console.WriteLine("No hay procesos en cola de LISTOS.");
                        }
                        Console.ReadKey();
                        break;

                    case 4:
                        Console.Write("PID a bloquear: ");
                        int pidBloq = int.Parse(Console.ReadLine());
                        Proceso pBloq = todosProcesos.Buscar(pidBloq);
                        if (pBloq != null)
                        {
                            colaListos.EliminarPorPID(pidBloq);
                            pBloq.Estado = "BLOQUEADO";
                            colaBloqueados.Encolar(pBloq);
                            Console.WriteLine("Proceso bloqueado.");
                        }
                        else
                        {
                            Console.WriteLine("Proceso no encontrado.");
                        }
                        Console.ReadKey();
                        break;

                    case 5:
                        Proceso pDesbloq = colaBloqueados.Desencolar();
                        if (pDesbloq != null)
                        {
                            pDesbloq.Estado = "LISTO";
                            colaListos.Encolar(pDesbloq);
                            Console.WriteLine($"Proceso {pDesbloq.Nombre} desbloqueado y enviado a LISTO.");
                        }
                        else
                        {
                            Console.WriteLine("No hay procesos bloqueados.");
                        }
                        Console.ReadKey();
                        break;

                    case 6:
                        Console.WriteLine("--- TODOS LOS PROCESOS ---");
                        todosProcesos.MostrarTodos();
                        Console.WriteLine("\n--- COLA DE LISTOS ---");
                        colaListos.Mostrar();
                        Console.WriteLine("\n--- COLA DE BLOQUEADOS ---");
                        colaBloqueados.Mostrar();
                        Console.ReadKey();
                        break;

                    case 7:
                        Console.Write("PID a buscar: ");
                        int pidBuscar = int.Parse(Console.ReadLine());
                        Proceso encontrado = todosProcesos.Buscar(pidBuscar);
                        Console.WriteLine(encontrado != null ? encontrado.ToString() : "No encontrado.");
                        Console.ReadKey();
                        break;

                    case 8:
                        colaListos.RotarCola();
                        Console.WriteLine("Cola circular de procesos rotada.");
                        colaListos.Mostrar();
                        Console.ReadKey();
                        break;
                }
            } while (opcion != 0);
        }
    }
}