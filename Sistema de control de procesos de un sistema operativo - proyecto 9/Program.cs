using System;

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

                opcion = LeerEntero("Opcion: ");

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre del proceso: ");
                        string nombre = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(nombre)) nombre = $"Proceso_{contadorPID}";

                        int prioridad;
                        do
                        {
                            prioridad = LeerEntero("Prioridad (1-10): ");
                        } while (prioridad < 1 || prioridad > 10);

                        int tiempo;
                        do
                        {
                            tiempo = LeerEntero("Tiempo de ejecucion (s > 0): ");
                        } while (tiempo <= 0);

                        Proceso nuevo = new Proceso(contadorPID++, nombre, prioridad, tiempo);
                        nuevo.Estado = "LISTO";
                        todosProcesos.Insertar(nuevo);
                        colaListos.Encolar(nuevo);
                        Console.WriteLine($"Proceso creado con PID {nuevo.PID} y puesto en LISTO.");
                        Pausar();
                        break;

                    case 2:
                        int pidEliminar = LeerEntero("PID a eliminar: ");
                        colaListos.EliminarPorPID(pidEliminar);
                        colaBloqueados.EliminarPorPID(pidEliminar);
                        bool eliminado = todosProcesos.Eliminar(pidEliminar);
                        Console.WriteLine(eliminado ? "Proceso eliminado." : "Proceso no encontrado.");
                        Pausar();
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
                        Pausar();
                        break;

                    case 4:
                        int pidBloq = LeerEntero("PID a bloquear: ");
                        Proceso pBloq = todosProcesos.Buscar(pidBloq);

                        if (pBloq == null)
                        {
                            Console.WriteLine("Proceso no encontrado.");
                        }
                        else if (pBloq.Estado != "LISTO")
                        {
                            // Evita bloquear procesos TERMINADOS o ya BLOQUEADOS
                            Console.WriteLine($"No se puede bloquear. El proceso esta en estado: {pBloq.Estado}.");
                        }
                        else
                        {
                            colaListos.EliminarPorPID(pidBloq);
                            pBloq.Estado = "BLOQUEADO";
                            colaBloqueados.Encolar(pBloq);
                            Console.WriteLine($"Proceso [{pBloq.PID}] {pBloq.Nombre} bloqueado.");
                        }
                        Pausar();
                        break;

                    case 5:
                        if (colaBloqueados.EstaVacia())
                        {
                            Console.WriteLine("No hay procesos bloqueados.");
                        }
                        else
                        {
                            Console.WriteLine("Procesos bloqueados actualmente:");
                            colaBloqueados.Mostrar();
                            int pidDesbloq = LeerEntero("PID a desbloquear (o 0 para desbloquear el primero): ");

                            Proceso pDesbloq = null;
                            if (pidDesbloq == 0)
                            {
                                pDesbloq = colaBloqueados.Desencolar();
                            }
                            else
                            {
                                pDesbloq = colaBloqueados.BuscarPorPID(pidDesbloq);
                                if (pDesbloq != null)
                                    colaBloqueados.EliminarPorPID(pidDesbloq);
                            }

                            if (pDesbloq != null)
                            {
                                pDesbloq.Estado = "LISTO";
                                colaListos.Encolar(pDesbloq);
                                Console.WriteLine($"Proceso [{pDesbloq.PID}] {pDesbloq.Nombre} desbloqueado y enviado a LISTO.");
                            }
                            else
                            {
                                Console.WriteLine("El PID indicado no esta en la cola de bloqueados.");
                            }
                        }
                        Pausar();
                        break;

                    case 6:
                        Console.WriteLine("--- TODOS LOS PROCESOS ---");
                        todosProcesos.MostrarTodos();
                        Console.WriteLine("\n--- COLA DE LISTOS ---");
                        colaListos.Mostrar();
                        Console.WriteLine("\n--- COLA DE BLOQUEADOS ---");
                        colaBloqueados.Mostrar();
                        Pausar();
                        break;

                    case 7:
                        int pidBuscar = LeerEntero("PID a buscar: ");
                        Proceso encontrado = todosProcesos.Buscar(pidBuscar);
                        Console.WriteLine(encontrado != null ? encontrado.ToString() : "No encontrado.");
                        Pausar();
                        break;

                    case 8:
                        if (colaListos.EstaVacia())
                        {
                            Console.WriteLine("No hay procesos en la cola de listos para rotar.");
                        }
                        else
                        {
                            colaListos.RotarCola();
                            Console.WriteLine("Cola circular de procesos rotada:");
                            colaListos.Mostrar();
                        }
                        Pausar();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        Pausar();
                        break;
                }
            } while (opcion != 0);
        }

        // Método auxiliar para evitar caídas si el usuario ingresa texto o deja vacío
        static int LeerEntero(string mensaje)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out valor))
                    return valor;
                Console.WriteLine("Entrada invalida. Ingrese un numero entero.");
            }
        }

        static void Pausar()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}