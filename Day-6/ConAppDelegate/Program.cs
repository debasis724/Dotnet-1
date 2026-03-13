using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppDelegate
{
    public delegate string OurDel(string name);
    class Program
    {
        static void Main(string[] args)
        {
            OurDel del = new OurDel(OurClass.Welcome);
            OurClass ourClass = new OurClass();
            OurDel del2 = new OurDel(ourClass.Display);
            Console.WriteLine(del2("Lets Discuss Delegates"));
            Console.WriteLine(del("Suresh"));
            Console.ReadKey();
        }
    }
}
