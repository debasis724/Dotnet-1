using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppEfDbFirst
{
    class Program
    {
        static void Main(string[] args)
        {
            //Display
            //CustomersDbEntities db = new CustomersDbEntities();
            //try
            //{
            //    foreach(var c in db.Customers)
            //    {
            //        Console.WriteLine("Customer Id: " + c.Id);
            //        Console.WriteLine("Customer Name: " + c.FName + " " + c.LName);
            //        Console.WriteLine("Customer Plan Monthly: " + c.MPlan);
            //        Console.WriteLine("Customer Start Date: " + ((DateTime) c.MSDate).ToShortDateString());
            //        Console.WriteLine("Customer End Date: " + ((DateTime)c.MEDate).ToShortDateString());
            //        Console.WriteLine("------------------------------------------");
            //    }
            //}
            //catch(Exception e)
            //{
            //    Console.WriteLine("Error!!!" + e.Message);
            //}
            //finally
            //{
            //    Console.ReadKey();
            //}
            //Create
            //try
            //{
            //    CustomersDbEntities db = new CustomersDbEntities();
            //    Customer customer = new Customer();
            //    Console.WriteLine("Enter Customer Id: ");
            //    customer.Id = int.Parse(Console.ReadLine());
            //    Console.WriteLine("Enter Customer First Name: ");
            //    customer.FName = Console.ReadLine();
            //    Console.WriteLine("Enter Customer Last Name: ");
            //    customer.LName = Console.ReadLine();
            //    Console.WriteLine("Enter Customer Plan Value: ");
            //    customer.MPlan = float.Parse(Console.ReadLine());
            //    Console.WriteLine("Enter Customer Start Date: ");
            //    customer.MSDate = DateTime.Parse(Console.ReadLine());
            //    Console.WriteLine("Enter Customer End Date: ");
            //    customer.MEDate = DateTime.Parse(Console.ReadLine());
            //    db.Customers.Add(customer);
            //    db.SaveChanges();
            //    Console.WriteLine("Record Inserted.");
            //}
            //catch(Exception e)
            //{
            //    Console.WriteLine("Error!!!" + e.Message);
            //}
            //finally
            //{
            //    Console.ReadKey();
            //}
            //Search
            //try
            //{
            //    CustomersDbEntities db = new CustomersDbEntities();
            //    Console.WriteLine("Enter Customer ID to find Customer Details: ");
            //    int id = int.Parse(Console.ReadLine());
            //    Customer customer = db.Customers.SingleOrDefault(x => x.Id == id);
            //    if(customer != null)
            //    {
            //        Console.WriteLine($"Recode found for Customer Id: {customer.Id}");
            //        Console.WriteLine("Customer Name: " + customer.FName + " " + customer.LName);
            //        Console.WriteLine("Customer Plan Monthly: " + customer.MPlan);
            //        Console.WriteLine("Customer Start Date: " + ((DateTime) customer.MSDate).ToShortDateString());
            //        Console.WriteLine("Customer End Date: " + ((DateTime) customer.MEDate).ToShortDateString());
            //    }
            //    else
            //    {
            //        Console.WriteLine($"No such Id {customer.Id} exists in Customer");
            //    }
                
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine("Error!!!" + e.Message);
            //}
            //finally
            //{
            //    Console.ReadKey();
            //}
            //Delete
            //try
            //{
            //    CustomersDbEntities db = new CustomersDbEntities();
            //    Console.WriteLine("Enter Customer ID to Delete");
            //    int id = int.Parse(Console.ReadLine());
            //    Customer customer = db.Customers.SingleOrDefault(x => x.Id == id);
            //    if (customer != null)
            //    {
            //        db.Customers.Remove(customer);
            //        db.SaveChanges();
            //        Console.WriteLine("Record Deleted.");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"No such Id {customer.Id} exists in Customer");
            //    }
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine("Error!!!" + e.Message);
            //}
            //finally
            //{
            //    Console.ReadKey();
            //}
            //update
            try
            {
                CustomersDbEntities db = new CustomersDbEntities();
                Console.WriteLine("Enter Customer ID to Update");
                int id = int.Parse(Console.ReadLine());
                Customer customer = db.Customers.SingleOrDefault(x => x.Id == id);
                if (customer != null)
                {
                    Console.WriteLine("Enter Customer First Name: ");
                    customer.FName = Console.ReadLine();
                    Console.WriteLine("Enter Customer Last Name: ");
                    customer.LName = Console.ReadLine();
                    Console.WriteLine("Enter Customer Plan Value: ");
                    customer.MPlan = float.Parse(Console.ReadLine());
                    Console.WriteLine("Enter Customer Start Date: ");
                    customer.MSDate = DateTime.Parse(Console.ReadLine());
                    Console.WriteLine("Enter Customer End Date: ");
                    customer.MEDate = DateTime.Parse(Console.ReadLine());
                    db.SaveChanges();
                    Console.WriteLine("Record Updated.");
                }
                else
                {
                    Console.WriteLine($"No such Customer Id {id} found.");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error!!!" + e.Message);
            }
            finally
            {
                Console.ReadKey();
            }
        }
    }
}
