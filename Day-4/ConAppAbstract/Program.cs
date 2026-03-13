using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppAbstract
{
    class Program
    {
        static void Main(string[] args)
        {
            OurDriveClass driveClass = new OurDriveClass();
            driveClass.Display();
            driveClass.Welcome("Sam");
            Console.WriteLine(driveClass.ourAbProp);
            Console.WriteLine(driveClass.AbProp);
            Console.ReadKey();
        }
    }
}
