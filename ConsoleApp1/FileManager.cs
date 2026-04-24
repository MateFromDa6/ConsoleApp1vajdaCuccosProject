using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class FileManager
    {
        public static List<coctail> readFiel(string FileName) 
        {
            List<coctail> coctails = new List<coctail>();
            try
            {
                foreach (var x in File.ReadAllLines(FileName, Encoding.UTF8)) 
                {
                    string[] data = x.Split(';');
                    if (data.Length == 6) 
                    {
                        coctails.Add(new coctail(data));
                    }
                }
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }
            return coctails;
        }
    }
}
