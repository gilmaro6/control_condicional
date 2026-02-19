using System;

namespace solucion_control_condicional
{
    internal class Program
    {
        public static string CheckNumber(int numero)
        {
            if (numero > 0)
            {
                return $"El número {numero} es positivo";
            }
            else if (numero < 0)
            {
                return $"El número {numero} es negativo";
            }
            else
            {
                return $"El número {numero} es cero";
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine(CheckNumber(5));
            Console.WriteLine(CheckNumber(-3));
            Console.WriteLine(CheckNumber(0));
        }
    }
}

