using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppClasses
{
    public class Dev:Emps
    {
        string project;
        string domain;
        public Dev()
        {
            Console.WriteLine("Developer Constructor: ");
            project = "Not Assigned";
            domain = "Not Given";
        }
        public override void Display()
        {
            base Display();
            Console.WriteLine("Projects" + project);
            Console.WriteLine("Domain" + domain);
        }

        public override void Register()
        {
            base Register();
            Console.WriteLine("Enter Domain:");
            domain = Console.ReadLine();
            Console.WriteLine("Enter Project:");
            project = Console.ReadLine();
        }
    }
}
