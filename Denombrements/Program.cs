using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Denombrements
{
    class Program
    {
        /// <summary>
        /// boucle de menu pour le calcul des permutations, arrangements et combinaisons
        /// </summary>
        /// <param name="args"></param>
        /// returns></returns>
        static int choix()
        {
            do
            {   Console.WriteLine("Permutation ...................... 1");
                Console.WriteLine("Arrangement ...................... 2");
                Console.WriteLine("Combinaison ...................... 3");
                Console.WriteLine("Quitter .......................... 0");
                Console.Write("Choix :                            ");
                int c = int.Parse(Console.ReadLine());
                if (c >= 0 && c < 4)
                {
                    return c;
                }
                else
                {
                    Console.WriteLine("Choix incorrect, recommencez");
                }
            } while (true);
        }

        static void Main(string[] args)
        {
            //appel du menu
            int c = choix();
            //traitement des choix
            switch (c)
            {
                case 0:
                    Environment.Exit(0);
                    break;
                case 1:
                    Console.Write("nombre total d'éléments à gérer = ");
                    int n1 = int.Parse(Console.ReadLine());
                    long r1 = 1;
                    for (int k = 1; k <= n1; k++)
                    {
                        r1 *= k;
                    }
                    Console.WriteLine(n1 + "! = " + r1);
                    break;
                case 2:
                    Console.Write("nombre total d'éléments à gérer = ");
                    int t2 = int.Parse(Console.ReadLine());
                    Console.Write("nombre d'éléments dans le sous ensemble = ");
                    int n2 = int.Parse(Console.ReadLine());
                    long r2 = 1;
                    for (int k = (t2 - n2 + 1); k <= t2; k++)
                    {
                        r2 *= k;
                    }
                    Console.WriteLine("A(" + t2 + "/" + n2 + ") = " + r2);
                    break;
                case 3:
                    Console.Write("nombre total d'éléments à gérer = ");
                    int t3 = int.Parse(Console.ReadLine());
                    Console.Write("nombre d'éléments dans le sous ensemble = ");
                    int n3 = int.Parse(Console.ReadLine());
                    //calcul de p
                    long p = 1;
                    for (int k = (t3 - n3 + 1); k <= t3; k++)
                    {
                        p *= k;
                    }
                    // calcul de q
                    long q = 1;
                    for (int k = 1; k <= n3; k++)
                    {
                        q *= k;
                    }
                    Console.WriteLine("C(" + t3 + "/" + n3 + ") = " + (p / q));
                    break;
            }
            Console.ReadLine();
        }
    }
}
