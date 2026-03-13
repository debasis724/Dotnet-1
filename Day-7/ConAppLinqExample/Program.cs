using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppLinqExample
{
    class Program
    {
        static void Main(string[] args)
        {
            //int[] nums = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 11, 12, 13, 13, 14 };
            //var evenNumbers = from mynums in nums where mynums % 2 == 0 select mynums;
            //Console.WriteLine("All Even Numbers are: ");
            //foreach(int i in evenNumbers)
            //{
            //    Console.WriteLine(i);
            //}
            //var oddNumbers = from mynums in nums where mynums % 2 == 1 select mynums;
            //Console.WriteLine("All Odd Numbers are: ");
            //foreach (int i in oddNumbers)
            //{
            //    Console.WriteLine(i);
            //}
            //var even = nums.Where(n => n % 2 == 0);
            //Console.WriteLine("Second time All Even Numbers are: ");
            //foreach (int i in even)
            //{
            //    Console.WriteLine(i);
            //}
            //var odd = nums.Where(n => n % 2 == 1);
            //Console.WriteLine("Second time All Odd Numbers are: ");
            //foreach (int i in even)
            //{
            //    Console.WriteLine(i);
            //}
            //Console.WriteLine("Total numbers in Array: " + nums.Count());
            //Console.WriteLine("Average of numbers in Array: " + nums.Average());
            //Console.WriteLine("Sum of numbers in Array: " + nums.Sum());
            //Console.WriteLine("Max of numbers in Array: " + nums.Max());
            //Console.WriteLine("Min of numbers in Array: " + nums.Min());

            //string[] name = { "aman", "sam", "ravi", "amit", "vijay", "jai", "gagan", "deep", "anil", "niraj" };
            //var query = name.Where(n => n.Contains("n"));
            //foreach(var n in query)
            //{
            //    Console.Write(n + ", ");
            //}
            //Console.WriteLine();
            //var query2 = name.Where(n => n.Contains("n") && n.Length >= 5);
            //foreach (var n in query2)
            //{
            //    Console.Write(n + ", ");
            //}

            List<Emp> emps = new List<Emp>()
            {
                new Emp() { Id = 1, Fname = "Debasis", Lname = "Pradhan", Salary = 10000.00, DOJ = new DateTime(day: 12, month: 1, year: 2022)},
                new Emp() { Id = 2, Fname = "Tanmaya", Lname = "Pradhan", Salary = 10000.00, DOJ = new DateTime(day: 13, month: 2, year: 2023)},
                new Emp() { Id = 3, Fname = "Ashutosh", Lname = "Pradhan", Salary = 10000.00, DOJ = new DateTime(day: 14, month: 3, year: 2024)},
                new Emp() { Id = 4, Fname = "Chinamaya", Lname = "Pradhan", Salary = 10000.00, DOJ = new DateTime(day: 15, month: 4, year: 2025)},
                new Emp() { Id = 5, Fname = "Rajesh", Lname = "Pradhan", Salary = 10000.00, DOJ = new DateTime(day: 15, month: 4, year: 2025)},
                new Emp() { Id = 6, Fname = "Rahul Dev", Lname = "Pradhan", Salary = 10000.00, DOJ = new DateTime(day: 15, month: 4, year: 2025)},
                new Emp() { Id = 7, Fname = "Chandrasekhar", Lname = "Rao", Salary = 10000.00, DOJ = new DateTime(day: 15, month: 4, year: 2025)},
                new Emp() { Id = 8, Fname = "Deepika", Lname = "Priyadarshini", Salary = 10000.00, DOJ = new DateTime(day: 15, month: 4, year: 2025)},
                new Emp() { Id = 9, Fname = "Lipika", Lname = "Priyadarshini", Salary = 10000.00, DOJ = new DateTime(day: 15, month: 4, year: 2025)},
                new Emp() { Id = 10, Fname = "Chandini", Lname = "Rao", Salary = 10000.00, DOJ = new DateTime(day: 15, month: 4, year: 2025)},
            };
            var query = emps.Where(e => e.Id >= 5);
            foreach(Emp emp in query)
            {
                Console.WriteLine(emp.Id + "--> " + emp.Fname + " " + emp.Lname + "--> " + emp.Salary + "--> " + emp.DOJ.ToShortDateString());
            }
            Console.WriteLine("Enter Id to find out Employee Details: ");
            try
            {
                int id = int.Parse(Console.ReadLine());
                Emp emp1 = emps.SingleOrDefault(e => e.Id == id);
                if (emp1 != null)
                {
                    Console.WriteLine("Record found as follws: ");
                    Console.WriteLine(emp1.Id + "--> " + emp1.Fname + " " + emp1.Lname + "--> " + emp1.Salary + "--> " + emp1.DOJ.ToShortDateString());
                }
                else
                {
                    Console.WriteLine("No such Employee Id exist");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Eror!!!" + e.Message);
            }
            finally
            {
                Console.WriteLine("End of Program.");
            }

            Console.WriteLine("Enter Name to find out Employee Details: ");
            try
            {
                string name = Console.ReadLine();
                Emp emp1 = emps.FirstOrDefault(e => e.Fname == name);
                if (emp1 != null)
                {
                    Console.WriteLine($"Record found for {emp1.Fname} as follws: ");
                    Console.WriteLine(emp1.Id + "--> " + emp1.Fname + " " + emp1.Lname + "--> " + emp1.Salary + "--> " + emp1.DOJ.ToShortDateString());
                }
                else
                {
                    Console.WriteLine("No such Employee Name exist");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Eror!!!" + e.Message);
            }
            finally
            {
                Console.WriteLine("End of Program.");
            }

            var res = emps.OrderBy(emp => emp.Fname).ToList();
            Console.WriteLine("In order of FName");
            foreach (Emp emp in res)
            {
                Console.WriteLine(emp.Id + "--> " + emp.Fname + " " + emp.Lname + "--> " + emp.Salary + "--> " + emp.DOJ.ToShortDateString());
            }
            var res2 = emps.OrderByDescending(emp => emp.Fname).ToList();
            Console.WriteLine("FName in Descending order");
            foreach (Emp emp in res2)
            {
                Console.WriteLine(emp.Id + "--> " + emp.Fname + " " + emp.Lname + "--> " + emp.Salary + "--> " + emp.DOJ.ToShortDateString());
            }
            Console.ReadKey();
        }
    }
}
