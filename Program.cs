using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lift
{
    internal class Program
    {
        static string SzamSzoveg(int szam)
        {
            string[] szavak = { "", "egy", "kettő", "három", "négy", "öt" };
            if (szam >= 1 && szam <= 5)
                return szavak[szam];
            return szam.ToString();
        }

        static void Main(string[] args)
        {
            Data data = new Data();
            List<Lift> lifts = data.ReadAll();

            Console.WriteLine($"3. feladat: Összes lifthasználat: {lifts.Count}");
            
            DateTime minIdo = lifts.Min(l => l.Ido);
            DateTime maxIdo = lifts.Max(l => l.Ido);
            Console.WriteLine($"4. feladat: Időszak: {minIdo:yyyy.MM.dd} - {maxIdo:yyyy.MM.dd}");
            
            int maxCelszint = lifts.Max(l => l.Cel);
            Console.WriteLine($"5. feladat: Célszint max: {maxCelszint}");
            
            Console.WriteLine("6. feladat:");
            int kartya = 0;
            int celszint = 0;
            bool sikeresKartya = false;
            bool sikeresCelszint = false;
            
            while (!sikeresKartya)
            {
                try
                {
                    Console.Write("\tKártya száma: ");
                    kartya = int.Parse(Console.ReadLine());
                    sikeresKartya = true;
                }
                catch
                {
                    Console.WriteLine("\tHibás bemenet! Kérem adjon meg egy számot.");
                }
            }
            
            while (!sikeresCelszint)
            {
                try
                {
                    Console.Write("\tCélszint száma: ");
                    celszint = int.Parse(Console.ReadLine());
                    sikeresCelszint = true;
                }
                catch
                {
                    Console.WriteLine("\tHibás bemenet! Kérem adjon meg egy számot.");
                }
            }
            
            Console.WriteLine($"\tKártya száma: {kartya}");
            Console.WriteLine($"\tCélszint száma: {SzamSzoveg(celszint)}");
            
            bool utazott = lifts.Any(l => l.CardId == kartya && l.Cel == celszint);
            if (utazott)
            {
                Console.WriteLine($"7. feladat: A(z) {kartya}. kártyával utaztak a(z) {celszint}. emeletre!");
            }
            else
            {
                Console.WriteLine($"7. feladat: A(z) {kartya}. kártyával nem utaztak a(z) {celszint}. emeletre!");
            }
            
            Console.WriteLine("8. feladat: Statisztika");
            var naponkent = lifts.GroupBy(l => l.Ido.Date)
                                 .OrderBy(g => g.Key)
                                 .Select(g => new { Datum = g.Key, Darab = g.Count() });
            
            foreach (var nap in naponkent)
            {
                Console.WriteLine($"\t{nap.Datum:yyyy.MM.dd} - {nap.Darab}x");
            }

            Console.ReadKey();
        }
    }
}
