using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SommaNumeroCoprimi
{
    internal class Program
    {
        static bool SeCoprimi(int a, int b)
        {
            while (b != 0)
            {
                int x = b;
                b = a % b;
                a = x;
            }
            return a == 1;
        }

        static int SommaCoprimi(int n)
        {
            int somma = 0;
            for (int i = 1; i < n; i++)
            {
                if (SeCoprimi(n, i))
                {
                    somma += i;
                }
            }
            return somma;
        }










        static void Main()
        {
            Console.WriteLine("Inserisci un numero:");
            int numero = int.Parse(Console.ReadLine());

            Console.WriteLine(SommaCoprimi(numero));


        }
    }
}
