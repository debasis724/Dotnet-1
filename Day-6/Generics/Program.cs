using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    class Program
    {
        static void Main(string[] args)
        {
            OurGen<string, int> obj = new OurGen<string, int>("Hello", 1);
            obj.Display();
            OurGen<string, int> obj1 = new OurGen<string,int>("Yo",1);
            obj1.Display();
        }
    }
}
