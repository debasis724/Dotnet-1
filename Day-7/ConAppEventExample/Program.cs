using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConAppEventExample
{
    //public delegate void PrintDetails();
    class Program
    {
        //event PrintDetails Print;

        //void Show()
        //{
        //    Console.WriteLine("This progtam illustrate how to subscribe object to an event.");
        //    Console.WriteLine("This method will not execute since the event has not been raised");
        //}
        //static void Main(string[] args)
        //{
        //    Program objTestEvent = new Program();
        //    objTestEvent.Print += new PrintDetails(objTestEvent.Show);
        //    Console.WriteLine("DO you wanna print if you press p: ");
        //    string print = Console.ReadLine().ToLower();
        //    if(print == "p")
        //    {
        //        objTestEvent.Print.Invoke();
        //    }
        //    Console.ReadKey();
        //}
        static void Main(String[] args)
        {
            Order order1 = new Order();
            order1.OnCreated += Email.Send;
            order1.OnCreated += SMS.Send;
            Console.WriteLine("Enter your Mobile Number: ");
            string mobile = Console.ReadLine();
            Console.WriteLine("Enter your Email Id: ");
            string email = Console.ReadLine();
            Console.WriteLine("Enter Food Items you want to order: ");
            string orderItems = Console.ReadLine();
            order1.OrderPlace(email, mobile, orderItems);
            Console.ReadKey();

        }
    }
}
