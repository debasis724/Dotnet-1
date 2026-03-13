using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppClasses
{
    class Program
    {
        static void Main(string[] args)
        {
            // Pubic, Private, Protected
            //--------------------------------------------------------------------------
            //Emp emp = new Emp();
            //Console.WriteLine("Initial Details:");
            //Console.WriteLine($"ID: {emp.Id} Name: {emp.Name} Salary: {emp.Salary}");
            //Console.WriteLine("Enter Id:");
            //emp.Id = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter Name:");
            //emp.Name = Console.ReadLine();
            //Console.WriteLine("Enter Salary:");
            //emp.Salary = int.Parse(Console.ReadLine());
            //Console.WriteLine("Employee Details: ");
            //Console.WriteLine($"ID: {emp.Id} Name: {emp.Name} Salary: {emp.Salary}");
            //Console.ReadKey();
            // --------------------------------------------------------------------------

            //Product.GST = 0.18;
            //Product product1 = new Product();
            //Console.WriteLine("Enter Product One Id:");
            //product1.PId = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter Product One Name:");
            //product1.PName = Console.ReadLine();
            //Console.WriteLine("Enter Product One Price:");
            //product1.PPrice = double.Parse(Console.ReadLine());
            //Console.WriteLine("Enter Product One MfgDate:");
            //product1.MfgDate = DateTime.Parse(Console.ReadLine());

            //Product product2 = new Product()
            //{
            //    PId = 1,
            //    PName = "Organic Shampoo",
            //    PPrice = 560.56,
            //    MfgDate = new DateTime(day: 12, month: 1, year: 2025)
            //};

            //Console.WriteLine("Product One Details as follows:");
            //Console.WriteLine("Product 1 Id: " + product1.PId);
            //Console.WriteLine("Product 1 Name: " + product1.PName);
            //Console.WriteLine("Product 1 Price: " + product1.PPrice);
            //Console.WriteLine("Product 1 Manufacturing Date: " + product1.MfgDate);
            //Console.WriteLine("Product 1 Total Price: " + (product1.PPrice+( Product.GST * product1.PPrice)) );

            //Console.WriteLine("Product Two Details as follows:");
            //Console.WriteLine("Product 2 Id: " + product2.PId);
            //Console.WriteLine("Product 2 Name: " + product2.PName);
            //Console.WriteLine("Product 2 Price: " + product2.PPrice);
            //Console.WriteLine("Product 2 Manufacturing Date: " + product2.MfgDate);
            //Console.WriteLine("Product 2 Total Price: " + (product2.PPrice + (Product.GST * product2.PPrice)) );

            Emps emp = new Emps();
            Dev dev = new Dev();
            AppDev appdev = new AppDev();

            Console.WriteLine("enter employee details");
            emp.Register();
            Console.WriteLine("enter developer details");
            dev.Register();
            Console.WriteLine("enter app-developer details");
            appdev.Register();

            emp.Display();
            dev.Display();
            appdev.Display();

            Console.ReadKey();
        }
    }
}
