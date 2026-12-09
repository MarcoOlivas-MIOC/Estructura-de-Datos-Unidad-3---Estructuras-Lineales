using Proyecto4_Calculadora;
using System;

namespace Proyecto_4_Calculadora
{
    internal class Program
    {
        static int Prioridad(char operador)
        {
            if (operador == '+' || operador == '-')
                return 1;

            if (operador == '*' || operador == '/')
                return 2;

            if (operador == '^')
                return 3;

            
            return 0;
        }

        static string InfijaAPostfija(string expresion)
        {
            Pila pila = new Pila();
            string salida = "";

            for (int i = 0; i < expresion.Length; i++)
            {
                char caracter = expresion[i];

                
                if (char.IsWhiteSpace(caracter))
                    continue;

               
                if (char.IsDigit(caracter))
                {
                    while (i < expresion.Length && char.IsDigit(expresion[i]))
                    {
                        salida += expresion[i];
                        i++;
                    }
                    salida += " "; 
                    i--; 
                }
                else if (caracter == '(')
                {
                    pila.Apilar(caracter);
                }
                else if (caracter == ')')
                {
                    
                    while (!pila.Vacia() && pila.Tope() != '(')
                    {
                        salida += pila.Desapilar() + " ";
                    }

                    if (!pila.Vacia())
                        pila.Desapilar(); 
                }
               
                else if ("+-*/^".Contains(caracter))
                {
                    while (!pila.Vacia() &&
                          (Prioridad(pila.Tope()) > Prioridad(caracter) ||
                          (Prioridad(pila.Tope()) == Prioridad(caracter) && caracter != '^')))
                    {
                        salida += pila.Desapilar() + " ";
                    }

                    pila.Apilar(caracter);
                }
            }

            while (!pila.Vacia())
            {
                salida += pila.Desapilar() + " ";
            }

            return salida.Trim();
        }

        static void Main()
        {
            Console.WriteLine("=== CALCULADORA ===");

            Console.Write("Expresión: ");
            string expresion = Console.ReadLine();

            string postfija = InfijaAPostfija(expresion);

            Console.WriteLine($"Postfija: {postfija}");

            Console.ReadKey();
        }
    }
}