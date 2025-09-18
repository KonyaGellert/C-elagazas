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
            Console.Write("Kérek egy számot és megmondom melyik honap(1-12): ");
            int honap = int.Parse(Console.ReadLine());
            if(honap == 1)
            {
                Console.WriteLine("Január");
            }
            else if (honap == 2)
            {
                Console.WriteLine("Február");
            }
            else if (honap == 3)
            {
                Console.WriteLine("Március");
            }
            else if (honap == 4)
            {
                Console.WriteLine("Április");
            }
            else if (honap == 5)
            {
                Console.WriteLine("Május");
            }
            else if (honap == 6)
            {
                Console.WriteLine("Június");
            }
            else if (honap == 7)
            {
                Console.WriteLine("Július");
            }
            else if (honap == 8)
            {
                Console.WriteLine("Augusztus");
            }
            else if (honap == 9)
            {
                Console.WriteLine("Szeptember");
            }
            else if (honap == 10)
            {
                Console.WriteLine("Október");
            }
            else if (honap == 11)
            {
                Console.WriteLine("November");
            }
            else if (honap == 12)
            {
                Console.WriteLine("December");
            }
            else
            {
                Console.WriteLine("Nincs ilyen honap.");
            }



            //feladat4

            Console.Write("Kérem az életkorod és megmondom szavazhat-e: ");
            int eletkor = int.Parse(Console.ReadLine());
            if (eletkor >= 18)
            {
                Console.WriteLine("Szavazhatsz.");
            }
            else
            {
                Console.WriteLine("Nem szavazhatsz.");
            }


            //feladat5

            Console.Write("Adja meg egy értékelést (1-5): ");
            int ertekeles = int.Parse(Console.ReadLine());
            if(ertekeles == 5)
            {
                Console.WriteLine("Jeles");
            }
            else if (ertekeles == 4)
            {
                Console.WriteLine("Jó");
            }
            else if (ertekeles == 3)
            {
                Console.WriteLine("Közepes");
            }
            else if (ertekeles == 2)
            {
                Console.WriteLine("Elégséges");
            }
            else if (ertekeles == 1)
            {
                Console.WriteLine("Elégtelen");
            }
            else
            {
                Console.WriteLine("Nincs ilyen értékelés.");
            }

            //feladat6

            int szam1 = 10;
            Console.Write("Találd ki melyik számra gondoltam");
            int tipp = int.Parse(Console.ReadLine());
            if(tipp == szam1)
            {
                Console.WriteLine("Eltaláltad.");
            }
            else
            {
                Console.WriteLine("Nem nyert :(");
            }


            //feladat7

            Console.Write("Kérek egy számot és megmondom h hogy egy szám pozitív páros szám-e.: ");
            int szam2 = int.Parse(Console.ReadLine());
            if (szam2 > 0 && szam2 % 2 == 0)
            {
                Console.WriteLine("A szám pozitív páros szám.");
            }
            else
            {
                Console.WriteLine("A szám nem pozitív páros szám.");
            }



            //feladat8

            Console.Write("Kérek egy karaktert és eldöntöm karakter vagy szám-e.: ");
            char karakter = char.Parse(Console.ReadLine());
            if (char.IsLetter(karakter))
            {
                Console.WriteLine("A karakter betű.");
            }
            else if (char.IsDigit(karakter))
            {
                Console.WriteLine("A karakter szám.");
            }
            else
            {
                Console.WriteLine("A karakter nem betű és nem szám.");
            }


            //feladat9
            Console.Write("Kérek egy jelszót és megmondom beléhetsz-e.: ");
            string jelszo = Console.ReadLine();
            if (jelszo == "titok123")
            {
                Console.WriteLine("Beléptél.");
            }
            else
            {
                Console.WriteLine("Nem léptél be.");
            }



            //feladat10

            Console.Write("Kérek három számot megmondom melyik a nagyobb.");
            Console.Write("Kérem az első számot: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Kérem a második számot: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Kérem a harmadik számot: ");
            int c = int.Parse(Console.ReadLine());

            if (a >= b && a >= c)
            {
                Console.WriteLine("A legnagyobb szám: " + a);
            }
            else if (b >= a && b >= c)
            {
                Console.WriteLine("A legnagyobb szám: " + b);
            }
            else
            {
                Console.WriteLine("A legnagyobb szám: " + c);
            }


























        }
    }
}
