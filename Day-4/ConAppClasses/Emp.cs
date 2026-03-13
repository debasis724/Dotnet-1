using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppClasses
{
    class Emp
    {
        int id;
        string name;
        double salary;
        
        public Emp()
        {
            Console.WriteLine("Emp Constructor Call");
            id = 0;
            name = "Not given";
            salary = 70000000.98;
        }

        public int Id { get { return id; } set { id = value; } }
        public string Name 
        { 
            get 
            { 
                if(name == "Invalid Name")
                {
                    Console.WriteLine("Name must have 6 characters");
                }
                return name; 
            } 
            set 
            {
                if (value.Length < 6)
                {
                    name = "Invalid Name";
                }
                else
                {
                    name = value;
                } 
            } 
        }
        public double Salary { get { return salary; } set { salary = value; } }
    }
}
