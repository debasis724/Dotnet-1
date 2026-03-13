using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropertiesExercise
{
    class Program
    {
        static void Main(string[] args)
        {
            Employee employee1 = new Employee();
            Employee employee2 = new Employee();
            Employee employee3 = new Employee();

            Console.WriteLine("Enter Employee 1 Id: ");
            employee1.Id = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Employee 1 Name: ");
            employee1.Name = Console.ReadLine();
            Console.WriteLine("Enter Employee 1 Salary: ");
            employee1.Salary = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter Employee 2 Id: ");
            employee2.Id = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Employee 2 Name: ");
            employee2.Name = Console.ReadLine();
            Console.WriteLine("Enter Employee 2 Salary: ");
            employee2.Salary = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter Employee 3 Id: ");
            employee3.Id = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Employee 3 Name: ");
            employee3.Name = Console.ReadLine();
            Console.WriteLine("Enter Employee 3 Salary: ");
            employee3.Salary = double.Parse(Console.ReadLine());

            Console.WriteLine($"Employee 1 details: Id : {employee1.Id} Name: {employee1.Name} Salary: {employee1.Salary}");
            Console.WriteLine($"Employee 2 details: Id : {employee2.Id} Name: {employee2.Name} Salary: {employee2.Salary}");
            Console.WriteLine($"Employee 3 details: Id : {employee3.Id} Name: {employee3.Name} Salary: {employee3.Salary}");
            Console.WriteLine("No of Employees: " + Employee.Noe);

        }
    }
}
