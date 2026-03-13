using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropertiesExercise
{
    class Employee
    {
        int id;
        string name;
        double salary;
        static int noe = 0;

        public Employee()
        {
            Console.WriteLine("Employee Constructor Call");
            id = 0;
            name = "Not given";
            salary = 55555;
            noe++;
        }


        public int Id { get; set; }
        public string Name { get; set; }
        public double Salary 
        {
            get
            {
                if(salary == 0)
                {
                    Console.WriteLine("Invalid Salary!!");
                }

                return salary;
            } 
            set
            {
                if (value<10000 || value>100000){
                    salary = 0;
                }
                else
                {
                    salary = value;
                }
            } 
        }
        public static int Noe { get { return noe; } }
    }
}
