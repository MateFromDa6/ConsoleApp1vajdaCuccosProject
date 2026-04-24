using System.Threading.Channels;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Fried!");
            foreach (var x in FileManager.readFiel("Új szöveges dokumentum.txt"))
            {
                Console.WriteLine(x);
            }
            barClass bar = new barClass( "IceMan", "S-ish in da rocks", "Bods street,Dondas Street 144");
            bar.menu = FileManager.readFiel("Új szöveges dokumentum.txt");
            Console.WriteLine("-----------------------------------------------------------");
            //agv price
            var avgPrice = bar.menu.Average(x => x.price);
            Console.WriteLine(avgPrice);
            Console.WriteLine("-----------------------------------------------------------");
            //most common alcohol type
            var mostcomonalcohol = bar.menu.GroupBy(x => x.alchocolType).OrderByDescending(x => x.Count()).ToList();
            foreach (var x in mostcomonalcohol)
            {
                Console.WriteLine($"{x.Key} {x.Count()}");
            }
            //highest pecentage
            Console.WriteLine("-----------------------------------------------------------");
            var highestpercentage= bar.menu.OrderByDescending(x =>x.percentage).ToList();
            foreach (var x in highestpercentage)
            {
                Console.WriteLine($"{x}");
            }
            
            Console.WriteLine("-----------------------------------------------------------");
            //cheapest coctail
            var cheapestcoctail = bar.menu.OrderBy(x => x.price).ToList();
            Console.WriteLine(cheapestcoctail.First());
            Console.WriteLine("-----------------------------------------------------------");
            //all virgin coctails
            var virgincoctails = bar.menu.Where(x => x.containsAlcohol == false).ToList();
            foreach (var item in virgincoctails)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("-----------------------------------------------------------");
            //all coctails with more than 10% alcohol
            var coctailswithmorethan20percent = bar.menu.Where(x => x.percentage > 20).ToList();
            foreach (var item in coctailswithmorethan20percent)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("-----------------------------------------------------------");
            //all coctails with more than 3 dl
            var coctailswithmorethan3dl = bar.menu.Where(x => x.dl > 3).ToList();
            foreach (var item in coctailswithmorethan3dl)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("-----------------------------------------------------------");
            //order a coctail
            bar.order("Mojito");
            Console.WriteLine("-----------------------------------------------------------");
            //write the bars details   
            Console.WriteLine(bar);
            Console.WriteLine("-----------------------------------------------------------");
            //longest name coctail
            var longestnamecoctail = bar.menu.OrderByDescending(x => x.name.Length).ToList();
            Console.WriteLine(longestnamecoctail.First());
            Console.WriteLine("-----------------------------------------------------------");
            bar.pay("card");
        }

    }
}
