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
        public barClass(string bartenderName, string barName, List<coctail> menu, string address)
        {
            this.bartenderName = bartenderName;
            this.barName = barName;
            this.menu = menu;
            this.address = address;
        }
        public barClass(string[] data, List<coctail> menu)
        {
            bartenderName = data[0];
            barName = data[1];
            address = data[2];
            this.menu = menu;
        }

    }
    
}
