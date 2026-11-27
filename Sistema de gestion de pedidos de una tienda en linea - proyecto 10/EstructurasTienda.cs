using System;

namespace Proyecto10_TiendaPedidos
{
    public class ListaProductos
    {
        private Nodo inicio;

        private class Nodo
        {
            public Producto Datos;
            public Nodo Siguiente;
            public Nodo(Producto datos) { Datos = datos; Siguiente = null; }
        }

        public void Insertar(Producto p)
        {
            Nodo nuevo = new Nodo(p);
            if (inicio == null) { inicio = nuevo; return; }
            Nodo actual = inicio;
            while (actual.Siguiente != null) actual = actual.Siguiente;
            actual.Siguiente = nuevo;
        }

        public Producto Buscar(int id)
        {
            Nodo actual = inicio;
            while (actual != null)
            {
                if (actual.Datos.ID == id) return actual.Datos;
                actual = actual.Siguiente;
            }
            return null;
        }

        public bool Eliminar(int id)
        {
            if (inicio == null) return false;
            if (inicio.Datos.ID == id) { inicio = inicio.Siguiente; return true; }

            Nodo actual = inicio;
            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.Datos.ID == id)
                {
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }

        public void MostrarInventario()
        {
            if (inicio == null)
            {
                Console.WriteLine("Inventario vacio.");
                return;
            }
            Nodo actual = inicio;
            while (actual != null)
            {
                Console.WriteLine(actual.Datos.ToString());
                actual = actual.Siguiente;
            }
        }
    }

    public class ColaPedidos
    {
        private Nodo frente;
        private Nodo final;

        private class Nodo
        {
            public Pedido Datos;
            public Nodo Siguiente;
            public Nodo(Pedido datos) { Datos = datos; Siguiente = null; }
        }

        public void Encolar(Pedido pedido)
        {
            Nodo nuevo = new Nodo(pedido);
            if (final == null)
            {
                frente = final = nuevo;
                return;
            }
            final.Siguiente = nuevo;
            final = nuevo;
        }

        public Pedido Desencolar()
        {
            if (frente == null) return null;
            Pedido p = frente.Datos;
            frente = frente.Siguiente;
            if (frente == null) final = null;
            return p;
        }

        public bool CancelarPedido(int numero)
        {
            if (frente == null) return false;
            if (frente.Datos.Numero == numero)
            {
                frente.Datos.Estado = "Cancelado";
                frente = frente.Siguiente;
                if (frente == null) final = null;
                return true;
            }

            Nodo actual = frente;
            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.Datos.Numero == numero)
                {
                    actual.Siguiente.Datos.Estado = "Cancelado";
                    if (actual.Siguiente == final) final = actual;
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }

        public void MostrarPendientes()
        {
            if (frente == null)
            {
                Console.WriteLine("No hay pedidos pendientes en cola normal.");
                return;
            }
            Nodo actual = frente;
            while (actual != null)
            {
                Console.WriteLine(actual.Datos.ToString());
                actual = actual.Siguiente;
            }
        }

        public void BuscarPorCliente(string cliente)
        {
            Nodo actual = frente;
            bool encontrado = false;
            while (actual != null)
            {
                if (actual.Datos.Cliente.ToLower().Contains(cliente.ToLower()))
                {
                    Console.WriteLine(actual.Datos.ToString());
                    encontrado = true;
                }
                actual = actual.Siguiente;
            }
            if (!encontrado) Console.WriteLine("Sin pedidos pendientes para ese cliente.");
        }
    }

    public class ColaPrioridadPedidos
    {
        private Nodo cabeza;

        private class Nodo
        {
            public Pedido Datos;
            public Nodo Siguiente;
            public Nodo(Pedido datos) { Datos = datos; Siguiente = null; }
        }

        public void EncolarUrgente(Pedido pedido)
        {
            Nodo nuevo = new Nodo(pedido);
            if (cabeza == null || pedido.Prioridad < cabeza.Datos.Prioridad)
            {
                nuevo.Siguiente = cabeza;
                cabeza = nuevo;
                return;
            }

            Nodo actual = cabeza;
            while (actual.Siguiente != null && actual.Siguiente.Datos.Prioridad <= pedido.Prioridad)
            {
                actual = actual.Siguiente;
            }
            nuevo.Siguiente = actual.Siguiente;
            actual.Siguiente = nuevo;
        }

        public Pedido AtenderUrgente()
        {
            if (cabeza == null) return null;
            Pedido p = cabeza.Datos;
            cabeza = cabeza.Siguiente;
            return p;
        }

        public bool CancelarPedido(int numero)
        {
            if (cabeza == null) return false;
            if (cabeza.Datos.Numero == numero)
            {
                cabeza.Datos.Estado = "Cancelado";
                cabeza = cabeza.Siguiente;
                return true;
            }

            Nodo actual = cabeza;
            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.Datos.Numero == numero)
                {
                    actual.Siguiente.Datos.Estado = "Cancelado";
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }

        public void MostrarUrgentes()
        {
            if (cabeza == null)
            {
                Console.WriteLine("No hay pedidos urgentes en cola.");
                return;
            }
            Nodo actual = cabeza;
            while (actual != null)
            {
                Console.WriteLine(actual.Datos.ToString());
                actual = actual.Siguiente;
            }
        }

        public void BuscarPorCliente(string cliente)
        {
            Nodo actual = cabeza;
            bool encontrado = false;
            while (actual != null)
            {
                if (actual.Datos.Cliente.ToLower().Contains(cliente.ToLower()))
                {
                    Console.WriteLine(actual.Datos.ToString());
                    encontrado = true;
                }
                actual = actual.Siguiente;
            }
            if (!encontrado) Console.WriteLine("Sin pedidos urgentes para ese cliente.");
        }
    }

    public class PilaHistorial
    {
        private Nodo tope;

        private class Nodo
        {
            public string Operacion;
            public Nodo Siguiente;
            public Nodo(string op) { Operacion = op; Siguiente = null; }
        }

        public void Apilar(string operacion)
        {
            Nodo nuevo = new Nodo(operacion);
            nuevo.Siguiente = tope;
            tope = nuevo;
        }

        public void MostrarHistorial()
        {
            if (tope == null)
            {
                Console.WriteLine("Historial vacio.");
                return;
            }
            Nodo actual = tope;
            while (actual != null)
            {
                Console.WriteLine($"- {actual.Operacion}");
                actual = actual.Siguiente;
            }
        }
    }
}
