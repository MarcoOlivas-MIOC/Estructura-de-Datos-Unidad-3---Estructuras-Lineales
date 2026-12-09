using System;

namespace Proyecto5_Navegador
{
    internal class Program
    {
        static Pila atras = new Pila();
        static Pila adelante = new Pila();
        static string actual = "Inicio";

        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("==== NAVEGADOR ====");
                Console.WriteLine($"Pagina actual: {actual}");
                Console.WriteLine("1. Visitar pagina");
                Console.WriteLine("2. Atras");
                Console.WriteLine("3. Adelante");
                Console.WriteLine("0. Salir");
                Console.Write("Opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = -1; // Evita salir del bucle si la entrada no es numérica
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nueva pagina: ");
                        string nuevaPagina = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(nuevaPagina))
                        {
                            atras.Push(actual);
                            actual = nuevaPagina.Trim();
                            adelante.Limpiar(); // Borra el historial hacia adelante
                        }
                        break;

                    case 2:
                        string anterior = atras.Pop();

                        if (anterior != null)
                        {
                            adelante.Push(actual);
                            actual = anterior;
                        }
                        break;

                    case 3:
                        string siguiente = adelante.Pop();

                        if (siguiente != null)
                        {
                            atras.Push(actual);
                            actual = siguiente;
                        }
                        break;
                }
            } while (opcion != 0);
        }
    }
}