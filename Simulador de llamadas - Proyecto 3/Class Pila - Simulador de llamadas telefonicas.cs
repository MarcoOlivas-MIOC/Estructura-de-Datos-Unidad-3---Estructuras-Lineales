using System;

namespace Proyecto3_Llamadas
{
    public class Pila
    {
        private Nodo tope;

        private class Nodo
        {
            public string Datos;
            public Nodo Siguiente;

            public Nodo(string datos)
            {
                Datos = datos;
            }
        }

        public bool Apilar(string llamada)
        {
            if (string.IsNullOrWhiteSpace(llamada))
                return false;

            Nodo nuevo = new Nodo(llamada.Trim());
            nuevo.Siguiente = tope;
            tope = nuevo;
            return true;
        }

        public string Desapilar()
        {
            if (tope == null)
                return null;

            string llamada = tope.Datos;
            tope = tope.Siguiente;
            return llamada;
        }

        public void Mostrar()
        {
            if (tope == null)
            {
                Console.WriteLine("No hay llamadas en la pila.");
                return;
            }

            Nodo actual = tope;
            int posicion = 1;
            while (actual != null)
            {
                Console.WriteLine($"{posicion}. {actual.Datos}");
                actual = actual.Siguiente;
                posicion++;
            }
        }

        public string RecuperarUltimaLlamada()
        {
            return tope?.Datos;
        }

        public bool BuscarLlamada(string llamada)
        {
            if (string.IsNullOrWhiteSpace(llamada))
                return false;

            string termino = llamada.Trim();
            Nodo actual = tope;

            while (actual != null)
            {
                if (actual.Datos.Equals(termino, StringComparison.OrdinalIgnoreCase) ||
                    actual.Datos.Equals($"Cliente: {termino}", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }

        public bool EliminarLlamada(string llamada)
        {
            if (tope == null || string.IsNullOrWhiteSpace(llamada))
                return false;

            string termino = llamada.Trim();

            if (Coincide(tope.Datos, termino))
            {
                tope = tope.Siguiente;
                return true;
            }

            Nodo actual = tope;
            while (actual.Siguiente != null)
            {
                if (Coincide(actual.Siguiente.Datos, termino))
                {
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    return true;
                }
                actual = actual.Siguiente;
            }

            return false;
        }

        public bool RegistrarCliente(string cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente))
                return false;

            return Apilar("Cliente: " + cliente.Trim());
        }

        private bool Coincide(string datoNodo, string termino)
        {
            return datoNodo.Equals(termino, StringComparison.OrdinalIgnoreCase) ||
                   datoNodo.Equals($"Cliente: {termino}", StringComparison.OrdinalIgnoreCase);
        }
    }
}