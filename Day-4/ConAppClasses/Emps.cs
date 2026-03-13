using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppClasses
{
    public class Emps
    {
        int id;
        string name;
        string qual;

        public Emps()
        {
            Console.WriteLine("Emps Constructor");
            id = -1;
            name = "not given";
            qual = "not given";
        }
        public virtual void Register()
        {
            Console.WriteLine("Enter Id");
            id = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Name");
            name = Console.ReadLine();
            Console.WriteLine("Enter Quanification");
            qual = Console.ReadLine();
        }
        public virtual void display()
        {
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Qualification: " + qual);
        }
    }
}
