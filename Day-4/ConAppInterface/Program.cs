using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ConAppInterface
{
    public class Program
    {
        static void Main(string[] args)
        {
            //OurDriveClass ourDrive = new OurDriveClass();
            //ourDrive.Display();
            //Console.WriteLine("Our Interface Property" + ourDrive.MyProperty);
            //Console.ReadKey();

            OurClass obj = new OurClass();
            IOne one = new OurClass();
            ITwo two = new OurClass();

            one.Welcome("Sameer");
            two.Display();
            Console.ReadKey();
        }
    }
}
