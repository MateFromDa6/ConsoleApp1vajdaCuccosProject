using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class barClass
    {
        public string bartenderName { get; set; }
        public string barName { get; set; }
        public List<coctail> menu { get; set; }
        public string address { get; set; }
        public barClass(string bartenderName, string barName, string address)
        {
            this.bartenderName = bartenderName;
            this.barName = barName;
            this.address = address;
        }
        public barClass(List<coctail> menu)
        {
            this.menu = menu;
        }
        public void order(string coctailName)
        {
            int i = 1;
            foreach (var x in menu)
            {
                if (x.name == coctailName)
                {
                    Console.WriteLine($"You ordered {x.name} with {x.percentage}% alcohol, it contains alcohol: {x.containsAlcohol}, it's {x.dl} dl, the type of alcohol is {x.alchocolType} and it costs {x.price}.");
                    i++;
                    
                }
                else if (i == menu.Count)
                {
                    Console.WriteLine("We don't have that coctail.");
                }

            }
        }
        public override string ToString() 
        {
            return $"{bartenderName} {barName} {address}";
        }
        public void pay(string paymentMethod)
        {

            switch (paymentMethod)
            {
                case "cash":
                    Console.WriteLine("You paid with cash.");
                    break;
                case "card":
                    Console.WriteLine("You paid with card.");
                    break;
                case "mobile":
                    Console.WriteLine("You paid with mobile.");
                    break;
                default:
                    Console.WriteLine("Invalid payment method.");
                    break;
            }
        }
    }
    
}
