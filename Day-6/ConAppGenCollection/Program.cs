using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppGenCollection
{
    class Program
    {
        static void Main(string[] args)
        {
            //List<string> lst = new List<string>()
            //{
            //    "Rahul", "Papun", "Pintu"
            //};
            //Console.WriteLine("Number of Items:" + lst.Count);
            //Console.WriteLine("Capacity of List:" + lst.Capacity);
            //foreach (string item in lst)
            //{
            //    Console.WriteLine(item);
            //}
            //lst.Add("Raja");
            //Console.WriteLine("Number of Items after adding Raja:" + lst.Count);
            //foreach (string item in lst)
            //{
            //    Console.WriteLine(item);
            //}
            //string name = Console.ReadLine();
            //if (lst.Contains(name))
            //{
            //    Console.WriteLine("Find at index " + lst.IndexOf(name));
            //}
            //else
            //{
            //    Console.WriteLine("No such name found");
            //}
            //Console.ReadKey();
            //Dictionary<int, string> dictionary = new Dictionary<int, string>()
            //{
            //    {1, "Digital Camera" },
            //    {2, "Earphone" },
            //    {3, "Laptop" },
            //    {4, "IPhone" },
            //    {5, "Washing Machine" },
            //};
            //foreach(var product in dictionary)
            //{
            //    Console.WriteLine(product);
            //}
            //Console.WriteLine("Key \t\t Values");
            //foreach (var product in dictionary.Keys)
            //{
            //    Console.WriteLine(product + "\t\t" + dictionary[product]);
            //}

            //HashSet<string> set = new HashSet<string>()
            //{
            //    "Amit", "Vijaya", "Amit", "Raja", "Papun"
            //};
            //Console.WriteLine("Number of elements in HashSet: " + set.Count);
            //foreach(string s in set)
            //{
            //    Console.WriteLine(s);
            //}
            //Console.ReadKey();
            //HashSet<int> set1 = new HashSet<int>()
            //{
            //    1, 2, 3, 5
            //};
            //HashSet<int> set2 = new HashSet<int>()
            //{
            //    3, 4, 5
            //};
            //set1.UnionWith(set2);
            //Console.WriteLine("After Union: " + string.Join(", ", set1));
            //set1.IntersectWith(new HashSet<int> { 3, 5 });
            //Console.WriteLine("After Intersection: " + string.Join(", ", set1));
            //set1.ExceptWith(new HashSet<int> { 5 });
            //Console.WriteLine("After Difference: " + string.Join(", ", set1));
            //Console.ReadKey();

            List<Emp> emps = new List<Emp>()
            {
                new Emp() { Id = 1, Fname = "Debasis", Lname = "Pradhan", Salary = 10000.00, DOJ = new DateTime(day: 12, month: 1, year: 2025)},
                new Emp() { Id = 2, Fname = "Tanmaya", Lname = "Pradhan", Salary = 10000.00, DOJ = new DateTime(day: 12, month: 1, year: 2025)},
                new Emp() { Id = 3, Fname = "Ashutosh", Lname = "Pradhan", Salary = 10000.00, DOJ = new DateTime(day: 12, month: 1, year: 2025)},
                new Emp() { Id = 4, Fname = "Chinamaya", Lname = "Pradhan", Salary = 10000.00, DOJ = new DateTime(day: 12, month: 1, year: 2025)},
            };
            Console.WriteLine("Number of Employeees: " + emps.Count );
            Console.WriteLine("Id \t First Name \t Last Name \t Salary \t Date of Joining");
            foreach(Emp e in emps)
            {
                Console.Write(e.Id + "\t");
                Console.Write(e.Fname + "\t\t");
                Console.Write(e.Lname + "\t\t");
                Console.Write(e.Salary + "\t\t");
                Console.Write(e.DOJ.ToShortTimeString());
                Console.WriteLine();
            }
            Emp obj = new Emp();
            Console.WriteLine("Enter Id:");
            obj.Id = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter First Name:");
            obj.Fname = Console.ReadLine();
            Console.WriteLine("Enter Last Name:");
            obj.Lname = Console.ReadLine();
            Console.WriteLine("Enter Salary:");
            obj.Salary = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter Date of Joining:");
            obj.DOJ = DateTime.Parse(Console.ReadLine());
            emps.Add(obj);
            Console.WriteLine("Number of Employeees: " + emps.Count);
            Console.WriteLine("Id \t First Name \t Last Name \t Salary \t Date of Joining");
            foreach (Emp e in emps)
            {
                Console.Write(e.Id + "\t");
                Console.Write(e.Fname + "\t\t");
                Console.Write(e.Lname + "\t\t");
                Console.Write(e.Salary + "\t\t");
                Console.Write(e.DOJ.ToShortTimeString());
                Console.WriteLine();
            }
            Console.ReadKey();
        }
    }
}
