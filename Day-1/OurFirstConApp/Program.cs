using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OurFirstConApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string username;
            //Console.WriteLine("Enter User Name");
            //username = Console.ReadLine();
            //Console.WriteLine("Welocme " +username);
            //Console.ReadKey();
            //string fname, lname;
            //char grade;
            //double fee;
            //Console.WriteLine("Enter Student\'s First Name");
            //fname = Console.ReadLine();
            //Console.WriteLine("Enter Student\'s Last Name");
            //lname = Console.ReadLine();
            //Console.WriteLine("Enter Grade");
            //grade = char.Parse(Console.ReadLine());
            //Console.WriteLine("Enter Fee");
            //fee = double.Parse(Console.ReadLine());
            //Console.WriteLine("Student Detials are as follows:");
            //Console.WriteLine($"Full Name: {fname} {lname} \nGrade: {grade} \nFee: {fee}");
            //Console.ReadKey();
            string choice;
            do
            {
                Console.WriteLine("Enter a number to find out the table:");
                int num = int.Parse(Console.ReadLine());
                Console.WriteLine($"Table of {num}");
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine($"{num} * {i} = " + (num * i));
                }
                Console.WriteLine("Do you wanna continue.. if yes press y:");
                choice = Console.ReadLine();
            }
            while (choice.ToLower()=="y");
        }
    }
}
