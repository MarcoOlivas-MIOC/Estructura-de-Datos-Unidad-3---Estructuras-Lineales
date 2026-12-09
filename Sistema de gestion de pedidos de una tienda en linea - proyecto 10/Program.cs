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
                Console.WriteLine("6. Procesar pedido normal");
                Console.WriteLine("7. Atender pedido urgente");
                Console.WriteLine("8. Mostrar pedidos pendientes");
                Console.WriteLine("9. Mostrar historial");
                Console.WriteLine("10. Consultar inventario");
                Console.WriteLine("11. Buscar cliente");
                Console.WriteLine("12. Mostrar estadisticas");
                Console.WriteLine("0. Salir");

                opcion = LeerEntero("Opcion: ", 0, 12);

                switch (opcion)
                {
                    case 1:
                        string nom = LeerTexto("Nombre: ");
                        double precio = LeerDouble("Precio: ", 0.01);
                        int stock = LeerEntero("Existencias: ", 0);
                        string cat = LeerTexto("Categoria: ");

                        Producto prod = new Producto(contadorProductoID++, nom, precio, stock, cat);
                        inventario.Insertar(prod);
                        historial.Apilar($"Registrado producto #{prod.ID}: {prod.Nombre}");
                        Console.WriteLine("Producto registrado correctamente.");
                        Pausar();
                        break;

                    case 2:
                        int idBus = LeerEntero("ID del producto: ", 1);
                        Producto pBus = inventario.Buscar(idBus);
                        Console.WriteLine(pBus != null ? pBus.ToString() : "Producto no encontrado.");
                        Pausar();
                        break;

                    case 3:
                        int idElim = LeerEntero("ID del producto a eliminar: ", 1);
                        bool elim = inventario.Eliminar(idElim);
                        if (elim) historial.Apilar($"Eliminado producto #{idElim}");
                        Console.WriteLine(elim ? "Producto eliminado." : "Producto no encontrado.");
                        Pausar();
                        break;

                    case 4:
                        Console.WriteLine("--- PRODUCTOS DISPONIBLES ---");
                        inventario.MostrarInventario();
                        int idProdPed = LeerEntero("\nID del producto a pedir: ", 1);
                        Producto prodSeleccionado = inventario.Buscar(idProdPed);

                        if (prodSeleccionado == null)
                        {
                            Console.WriteLine("El producto no existe.");
                            Pausar();
                            break;
                        }

                        if (prodSeleccionado.Existencias <= 0)
                        {
                            Console.WriteLine("Producto agotado.");
                            Pausar();
                            break;
                        }

                        int cantidad = LeerEntero($"Cantidad (Max {prodSeleccionado.Existencias}): ", 1, prodSeleccionado.Existencias);
                        string cliente = LeerTexto("Cliente: ");
                        string fecha = LeerTexto("Fecha (dd/mm/aaaa): ");
                        int prio = LeerEntero("Prioridad (1 = Urgente, 2 = Normal): ", 1, 2);

                        double total = prodSeleccionado.Precio * cantidad;
                        prodSeleccionado.Existencias -= cantidad;

                        Pedido ped = new Pedido(contadorPedidoNum++, cliente, fecha, prodSeleccionado.ID, prodSeleccionado.Nombre, cantidad, total, prio);

                        if (prio == 1)
                            colaUrgente.EncolarUrgente(ped);
                        else
                            colaNormal.Encolar(ped);

                        historial.Apilar($"Registrado pedido #{ped.Numero} de {cliente} - ${total:F2} (Prioridad {prio})");
                        Console.WriteLine($"Pedido #{ped.Numero} registrado. Total: ${total:F2}");
                        Pausar();
                        break;

                    case 5:
                        int numCanc = LeerEntero("Numero de pedido a cancelar: ", 1);
                        Pedido cancelado = colaUrgente.CancelarPedido(numCanc) ?? colaNormal.CancelarPedido(numCanc);

                        if (cancelado != null)
                        {
                            // Devolver existencias al inventario si el producto aún existe
                            Producto prodDevuelto = inventario.Buscar(cancelado.ProductoID);
                            if (prodDevuelto != null)
                            {
                                prodDevuelto.Existencias += cancelado.Cantidad;
                            }
                            historial.Apilar($"Cancelado pedido #{numCanc} (Stock devuelto)");
                            Console.WriteLine("Pedido cancelado y stock restaurado.");
                        }
                        else
                        {
                            Console.WriteLine("Pedido no encontrado o ya fue procesado.");
                        }
                        Pausar();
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
                        Pausar();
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
                        Pausar();
                        break;

                    case 8:
                        Console.WriteLine("--- PEDIDOS URGENTES ---");
                        colaUrgente.MostrarUrgentes();
                        Console.WriteLine("\n--- PEDIDOS NORMALES ---");
                        colaNormal.MostrarPendientes();
                        Pausar();
                        break;

                    case 9:
                        Console.WriteLine("--- HISTORIAL DE OPERACIONES ---");
                        historial.MostrarHistorial();
                        Pausar();
                        break;

                    case 10:
                        Console.WriteLine("--- INVENTARIO ---");
                        inventario.MostrarInventario();
                        Pausar();
                        break;

                    case 11:
                        string cliBus = LeerTexto("Nombre del cliente: ");
                        Console.WriteLine("\n[En cola urgente]");
                        colaUrgente.BuscarPorCliente(cliBus);
                        Console.WriteLine("\n[En cola normal]");
                        colaNormal.BuscarPorCliente(cliBus);
                        Pausar();
                        break;

                    case 12:
                        Console.WriteLine("--- ESTADISTICAS ---");
                        Console.WriteLine($"Pedidos procesados: {pedidosProcesados}");
                        Console.WriteLine($"Ventas acumuladas: ${ventasTotales:F2}");
                        Pausar();
                        break;
                }
            } while (opcion != 0);
        }

        // Métodos auxiliares de validación
        static int LeerEntero(string mensaje, int min = int.MinValue, int max = int.MaxValue)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out valor) && valor >= min && valor <= max)
                    return valor;
                Console.WriteLine($"Entrada invalida. Ingrese un numero entero entre {min} y {max}.");
            }
        }

        static double LeerDouble(string mensaje, double min = double.MinValue)
        {
            double valor;
            while (true)
            {
                Console.Write(mensaje);
                if (double.TryParse(Console.ReadLine(), out valor) && valor >= min)
                    return valor;
                Console.WriteLine($"Entrada invalida. Ingrese un numero valido (minimo {min}).");
            }
        }

        static string LeerTexto(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string texto = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(texto))
                    return texto;
                Console.WriteLine("Este campo no puede quedar vacio.");
            }
        }

        static void Pausar()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}