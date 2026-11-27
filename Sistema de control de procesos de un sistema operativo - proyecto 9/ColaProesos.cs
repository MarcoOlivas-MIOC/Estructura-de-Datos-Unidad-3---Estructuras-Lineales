//ColaProcesos.cs
using System;

namespace Proyecto9_Procesos
{
    public class ColaProcesos
    {
        private Nodo frente;
        private Nodo final;

        private class Nodo
        {
            public Proceso Datos;
            public Nodo Siguiente;

            public Nodo(Proceso datos)
            {
                Datos = datos;
                Siguiente = null;
            }
        }

        public bool EstaVacia()
        {
            return frente == null;
        }

        // Encolar (circular si se desea recorrer cíclicamente)
        public void Encolar(Proceso proceso)
        {
            Nodo nuevo = new Nodo(proceso);
            if (frente == null)
            {
                frente = nuevo;
                final = nuevo;
                final.Siguiente = frente;
            }
            else
            {
                final.Siguiente = nuevo;
                final = nuevo;
                final.Siguiente = frente;
            }
        }

        public Proceso Desencolar()
        {
            if (frente == null) return null;

            Proceso eliminado = frente.Datos;

            if (frente == final)
            {
                frente = null;
                final = null;
            }
            else
            {
                frente = frente.Siguiente;
                final.Siguiente = frente;
            }

            return eliminado;
        }

        public Proceso BuscarPorPID(int pid)
        {
            if (frente == null) return null;

            Nodo actual = frente;
            do
            {
                if (actual.Datos.PID == pid)
                    return actual.Datos;
                actual = actual.Siguiente;
            } while (actual != frente);

            return null;
        }

        public bool EliminarPorPID(int pid)
        {
            if (frente == null) return false;

            Nodo actual = frente;
            Nodo anterior = final;

            do
            {
                if (actual.Datos.PID == pid)
                {
                    if (actual == frente && actual == final)
                    {
                        frente = null;
                        final = null;
                    }
                    else if (actual == frente)
                    {
                        frente = frente.Siguiente;
                        final.Siguiente = frente;
                    }
                    else if (actual == final)
                    {
                        final = anterior;
                        final.Siguiente = frente;
                    }
                    else
                    {
                        anterior.Siguiente = actual.Siguiente;
                    }
                    return true;
                }

                anterior = actual;
                actual = actual.Siguiente;
            } while (actual != frente);

            return false;
        }

        public void Mostrar()
        {
            if (frente == null)
            {
                Console.WriteLine("No hay procesos en la cola.");
                return;
            }

            Nodo actual = frente;
            do
            {
                Console.WriteLine(actual.Datos.ToString());
                actual = actual.Siguiente;
            } while (actual != frente);
        }

        // Rota el frente de la cola circular para administrar/planificar procesos
        public void RotarCola()
        {
            if (frente != null && frente != final)
            {
                frente = frente.Siguiente;
                final = final.Siguiente;
            }
        }
    }
}