using System;

namespace Proyecto10_TiendaPedidos
{
    internal class Program
    {
        static ListaProductos inventario = new ListaProductos();
        static ColaPedidos colaNormal = new ColaPedidos();
        static ColaPrioridadPedidos colaUrgente = new ColaPrioridadPedidos();
        static PilaHistorial historial = new PilaHistorial();

        static int contadorProductoID = 1;
        static int contadorPedidoNum = 1;
        static int pedidosProcesados = 0;
        static double ventasTotales = 0;

        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("=== GESTION DE PEDIDOS - TIENDA EN LINEA ===");
                Console.WriteLine("1. Registrar producto");
                Console.WriteLine("2. Buscar producto");
                Console.WriteLine("3. Eliminar producto");
                Console.WriteLine("4. Registrar pedido");
                Console.WriteLine("5. Cancelar pedido");
                Console.WriteLine("6. Procesar pedido");
                Console.WriteLine("7. Atender pedido urgente");
                Console.WriteLine("8. Mostrar pedidos pendientes");
                Console.WriteLine("9. Mostrar historial");
                Console.WriteLine("10. Consultar inventario");
                Console.WriteLine("11. Buscar cliente");
                Console.WriteLine("12. Mostrar estadisticas");
                Console.WriteLine("0. Salir");
                Console.Write("Opcion: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre: ");
                        string nom = Console.ReadLine();
                        Console.Write("Precio: ");
                        double precio = double.Parse(Console.ReadLine());
                        Console.Write("Existencias: ");
                        int stock = int.Parse(Console.ReadLine());
                        Console.Write("Categoria: ");
                        string cat = Console.ReadLine();

                        Producto prod = new Producto(contadorProductoID++, nom, precio, stock, cat);
                        inventario.Insertar(prod);
                        historial.Apilar($"Registrado producto #{prod.ID}: {prod.Nombre}");
                        Console.WriteLine("Producto registrado.");
                        Console.ReadKey();
                        break;

                    case 2:
                        Console.Write("ID del producto: ");
                        int idBus = int.Parse(Console.ReadLine());
                        Producto pBus = inventario.Buscar(idBus);
                        Console.WriteLine(pBus != null ? pBus.ToString() : "Producto no encontrado.");
                        Console.ReadKey();
                        break;

                    case 3:
                        Console.Write("ID del producto a eliminar: ");
                        int idElim = int.Parse(Console.ReadLine());
                        bool elim = inventario.Eliminar(idElim);
                        if (elim) historial.Apilar($"Eliminado producto #{idElim}");
                        Console.WriteLine(elim ? "Producto eliminado." : "No encontrado.");
                        Console.ReadKey();
                        break;

                    case 4:
                        Console.Write("Cliente: ");
                        string cliente = Console.ReadLine();
                        Console.Write("Fecha (dd/mm/aaaa): ");
                        string fecha = Console.ReadLine();
                        Console.Write("Productos (descripcion): ");
                        string items = Console.ReadLine();
                        Console.Write("Total: ");
                        double total = double.Parse(Console.ReadLine());
                        Console.Write("Prioridad (1 = Urgente, 2 = Normal): ");
                        int prio = int.Parse(Console.ReadLine());

                        Pedido ped = new Pedido(contadorPedidoNum++, cliente, fecha, items, total, prio);
                        if (prio == 1)
                            colaUrgente.EncolarUrgente(ped);
                        else
                            colaNormal.Encolar(ped);

                        historial.Apilar($"Registrado pedido #{ped.Numero} de {cliente} (Prioridad {prio})");
                        Console.WriteLine($"Pedido #{ped.Numero} registrado.");
                        Console.ReadKey();
                        break;

                    case 5:
                        Console.Write("Numero de pedido a cancelar: ");
                        int numCanc = int.Parse(Console.ReadLine());
                        bool cancelado = colaUrgente.CancelarPedido(numCanc) || colaNormal.CancelarPedido(numCanc);
                        if (cancelado) historial.Apilar($"Cancelado pedido #{numCanc}");
                        Console.WriteLine(cancelado ? "Pedido cancelado." : "Pedido no encontrado.");
                        Console.ReadKey();
                        break;

                    case 6:
                        Pedido atendido = colaNormal.Desencolar();
                        if (atendido != null)
                        {
                            atendido.Estado = "Procesado";
                            pedidosProcesados++;
                            ventasTotales += atendido.Total;
                            historial.Apilar($"Procesado pedido #{atendido.Numero} (${atendido.Total:F2})");
                            Console.WriteLine($"Procesado: {atendido}");
                        }
                        else
                        {
                            Console.WriteLine("No hay pedidos normales pendientes.");
                        }
                        Console.ReadKey();
                        break;

                    case 7:
                        Pedido urgente = colaUrgente.AtenderUrgente();
                        if (urgente != null)
                        {
                            urgente.Estado = "Procesado";
                            pedidosProcesados++;
                            ventasTotales += urgente.Total;
                            historial.Apilar($"Atendido pedido urgente #{urgente.Numero} (${urgente.Total:F2})");
                            Console.WriteLine($"Atendido urgente: {urgente}");
                        }
                        else
                        {
                            Console.WriteLine("No hay pedidos urgentes.");
                        }
                        Console.ReadKey();
                        break;

                    case 8:
                        Console.WriteLine("--- PEDIDOS URGENTES ---");
                        colaUrgente.MostrarUrgentes();
                        Console.WriteLine("\n--- PEDIDOS NORMALES ---");
                        colaNormal.MostrarPendientes();
                        Console.ReadKey();
                        break;

                    case 9:
                        Console.WriteLine("--- HISTORIAL DE OPERACIONES ---");
                        historial.MostrarHistorial();
                        Console.ReadKey();
                        break;

                    case 10:
                        Console.WriteLine("--- INVENTARIO ---");
                        inventario.MostrarInventario();
                        Console.ReadKey();
                        break;

                    case 11:
                        Console.Write("Nombre del cliente: ");
                        string cliBus = Console.ReadLine();
                        colaUrgente.BuscarPorCliente(cliBus);
                        colaNormal.BuscarPorCliente(cliBus);
                        Console.ReadKey();
                        break;

                    case 12:
                        Console.WriteLine("--- ESTADISTICAS ---");
                        Console.WriteLine($"Pedidos procesados: {pedidosProcesados}");
                        Console.WriteLine($"Ventas acumuladas: ${ventasTotales:F2}");
                        Console.ReadKey();
                        break;
                }
            } while (opcion != 0);
        }
    }
}
