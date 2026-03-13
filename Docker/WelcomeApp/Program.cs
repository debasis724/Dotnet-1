namespace WelcomeApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine("Welcome to Docker");
            Console.WriteLine("We are going to see how to dockerize an app");
            string fname;
            string lname;
            Console.WriteLine("Enter User First fName:");
            fname = Console.ReadLine();
            Console.WriteLine("Enter User Last fName:");
            lname = Console.ReadLine();
            Console.WriteLine("Welcome to Docker Mr. " + fname + " " + lname);
        }
    }
}
