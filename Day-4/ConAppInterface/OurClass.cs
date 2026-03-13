using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppInterface
{
    public class OurClass : IOne, ITwo
    {
        void IOne.Display()
        {
            Console.WriteLine("Display Method of Interface One");
        }

        void ITwo.Welcome(string name)
        {
            Console.WriteLine("Welcome to Interface Two Mr. " + name);
        }
    }
}
