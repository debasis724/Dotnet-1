using ConAppEfCoreDbFirst.Models;

namespace ConAppEfCoreDbFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Display
            //CustomersDbContext db = new CustomersDbContext();
            //try
            //{
            //    foreach (var c in db.Customers)
            //    {
            //        Console.WriteLine("Customer Id: " + c.Id);
            //        Console.WriteLine("Customer Name: " + c.Fname + " " + c.Lname);
            //        Console.WriteLine("Customer Plan Monthly: " + c.Mplan);
            //        Console.WriteLine("Customer Start Date: " + c.Msdate);
            //        Console.WriteLine("Customer End Date: " + c.Medate);
            //        Console.WriteLine("------------------------------------------");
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
            //Create
            //try
            //{
            //    CustomersDbContext db = new CustomersDbContext();
            //    Customer customer = new Customer();
            //    Console.WriteLine("Enter Customer Id: ");
            //    customer.Id = int.Parse(Console.ReadLine());
            //    Console.WriteLine("Enter Customer First Name: ");
            //    customer.Fname = Console.ReadLine();
            //    Console.WriteLine("Enter Customer Last Name: ");
            //    customer.Lname = Console.ReadLine();
            //    Console.WriteLine("Enter Customer Plan Value: ");
            //    customer.Mplan = float.Parse(Console.ReadLine());
            //    Console.WriteLine("Enter Customer Start Date: ");
            //    customer.Msdate = DateOnly.Parse(Console.ReadLine());
            //    Console.WriteLine("Enter Customer End Date: ");
            //    customer.Medate = DateOnly.Parse(Console.ReadLine());
            //    db.Customers.Add(customer);
            //    db.SaveChanges();
            //    Console.WriteLine("Record Inserted.");
            //}
            //catch (Exception e)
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
            //    CustomersDbContext db = new CustomersDbContext();
            //    Console.WriteLine("Enter Customer ID to find Customer Details: ");
            //    int id = int.Parse(Console.ReadLine());
            //    Customer customer = db.Customers.SingleOrDefault(x => x.Id == id);
            //    if (customer != null)
            //    {
            //        Console.WriteLine($"Recode found for Customer Id: {customer.Id}");
            //        Console.WriteLine("Customer Name: " + customer.Fname + " " + customer.Lname);
            //        Console.WriteLine("Customer Plan Monthly: " + customer.Mplan);
            //        Console.WriteLine("Customer Start Date: " + ((DateOnly)customer.Msdate).ToShortDateString());
            //        Console.WriteLine("Customer End Date: " + ((DateOnly)customer.Medate).ToShortDateString());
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
            //    CustomersDbContext db = new CustomersDbContext();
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
                CustomersDbContext db = new CustomersDbContext();
                Console.WriteLine("Enter Customer ID to Update");
                int id = int.Parse(Console.ReadLine());
                Customer customer = db.Customers.SingleOrDefault(x => x.Id == id);
                if (customer != null)
                {
                    Console.WriteLine("Enter Customer First Name: ");
                    customer.Fname = Console.ReadLine();
                    Console.WriteLine("Enter Customer Last Name: ");
                    customer.Lname = Console.ReadLine();
                    Console.WriteLine("Enter Customer Plan Value: ");
                    customer.Mplan = float.Parse(Console.ReadLine());
                    Console.WriteLine("Enter Customer Start Date: ");
                    customer.Msdate = DateOnly.Parse(Console.ReadLine());
                    Console.WriteLine("Enter Customer End Date: ");
                    customer.Medate = DateOnly.Parse(Console.ReadLine());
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
