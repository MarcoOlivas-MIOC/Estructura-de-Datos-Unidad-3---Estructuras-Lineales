using System;

namespace Proyecto10_TiendaPedidos
{
    public class Pedido
    {
        public int Numero { get; set; }
        public string Cliente { get; set; }
        public string Fecha { get; set; }
        public int ProductoID { get; set; }
        public string Productos { get; set; }
        public int Cantidad { get; set; }
        public double Total { get; set; }
        public int Prioridad { get; set; } // 1 = Alta/Urgente, 2 = Normal
        public string Estado { get; set; }  // Pendiente, Procesado, Cancelado

        public Pedido(int numero, string cliente, string fecha, int productoId, string productos, int cantidad, double total, int prioridad)
        {
            Numero = numero;
            Cliente = cliente;
            Fecha = fecha;
            ProductoID = productoId;
            Productos = productos;
            Cantidad = cantidad;
            Total = total;
            Prioridad = prioridad;
            Estado = "Pendiente";
        }

        public override string ToString()
        {
            return $"Pedido #{Numero} | Cliente: {Cliente} | Fecha: {Fecha} | Item: {Productos} (x{Cantidad}) | Total: ${Total:F2} | Prioridad: {Prioridad} | Estado: {Estado}";
        }
    }
}