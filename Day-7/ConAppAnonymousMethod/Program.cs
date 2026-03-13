using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppAnonymousMethod
{
    public delegate void OurDel(string name);
    public delegate double MathDel(double num1, double num2);
    class Program
    {
        static void Main(string[] args)
        {
            OurDel ourDel = s => { Console.WriteLine(s); };
            ourDel("Sameer");
            MathDel mathDel = (f, s) => f * s;
            Console.WriteLine("Result after multiplication: " + mathDel(12.45,2));
            ourDel += (msg) => Console.WriteLine("Here is msg for you: " + msg);
            ourDel("Sam");
            Console.ReadKey();
        }
    }
}
