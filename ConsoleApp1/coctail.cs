using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class coctail
    {
        public string name { get; set; }
        public int percentage { get; set; }
        public bool containsAlcohol { get; set; }
        public int dl { get; set; }
        public string alchocolType { get; set; }
        public int price { get; set; }

        public coctail (string name, int percentage, bool containsAlcohol, int dl, string alchocolType, int price)
        {
            this.name = name;
            this.percentage = percentage;
            this.containsAlcohol = containsAlcohol;
            this.dl = dl;
            this.alchocolType = alchocolType;
            this.price = price;
            
        }
        public coctail(string[] data) 

        {
            name = data[0];
            percentage = int.Parse(data[1]);
            containsAlcohol = bool.Parse(data[2]);
            dl = int.Parse(data[3]);
            alchocolType = data[4];
            price = int.Parse(data[5]);

        }
        public override string ToString()
        {
            return $"{name} {percentage} {containsAlcohol} {dl} {alchocolType} {price}";
        }
    }
}
