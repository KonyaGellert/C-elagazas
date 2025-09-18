using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KG_Feladat1
{
    internal class Program
    {
        static void Main(string[] args)
        //1.feladat
        {
            Console.Write("Kérem a számot: ");
            int szam = int.Parse(Console.ReadLine());
            if (szam % 2 == 0)
            {
                Console.WriteLine("A szám páros.");
            }
            else
            {
                Console.WriteLine("A szám páratlan.");
            }


            //feladat2  
            if (szam > 0)
            {
                Console.WriteLine("A szám pozitív.");
            }
            else if (szam < 0)
            {
                Console.WriteLine("A szám negatív.");
            }
            else
            {
                Console.WriteLine("A szám nulla.");
            }


            //feladat3


























        }
    }
}
