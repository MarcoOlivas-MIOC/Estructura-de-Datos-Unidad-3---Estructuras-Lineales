using System;

namespace Proyecto6_Tareas
{
    public class ListaDoble
    {
        private Nodo inicio;
        private Nodo fin;

        private class Nodo
        {
            public Tarea Datos;
            public Nodo Anterior;
            public Nodo Siguiente;

            public Nodo(Tarea tarea)
            {
                Datos = tarea;
            }
        }

        public void Insertar(Tarea tarea)
        {
            Nodo nuevo = new Nodo(tarea);

            if (inicio == null)
            {
                inicio = fin = nuevo;
                return;
            }

            fin.Siguiente = nuevo;
            nuevo.Anterior = fin;
            fin = nuevo;
        }

        public Tarea Buscar(int id)
        {
            Nodo actual = inicio;
            while (actual != null)
            {
                if (actual.Datos.Id == id)
                    return actual.Datos;

                actual = actual.Siguiente;
            }
            return null;
        }

        public bool Eliminar(int id)
        {
            Nodo actual = inicio;
            while (actual != null)
            {
                if (actual.Datos.Id == id)
                {
                    if (actual.Anterior != null)
                        actual.Anterior.Siguiente = actual.Siguiente;
                    else
                        inicio = actual.Siguiente;

                    if (actual.Siguiente != null)
                        actual.Siguiente.Anterior = actual.Anterior;
                    else
                        fin = actual.Anterior;

                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }

        public void Mostrar()
        {
            if (inicio == null)
            {
                Console.WriteLine("No hay tareas registradas.");
                return;
            }

            Nodo actual = inicio;
            while (actual != null)
            {
                Console.WriteLine(actual.Datos);
                actual = actual.Siguiente;
            }
        }

        public void MostrarInverso()
        {
            if (fin == null)
            {
                Console.WriteLine("No hay tareas registradas.");
                return;
            }

            Nodo actual = fin;
            while (actual != null)
            {
                Console.WriteLine(actual.Datos);
                actual = actual.Anterior;
            }
        }
    }
}