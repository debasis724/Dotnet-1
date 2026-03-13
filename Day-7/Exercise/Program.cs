using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise
{
    public delegate string OurGame(int energyLevel, int winningPossibility);
    class Program
    {
        static void Main(string[] args)
        {
            int energyLevel = 1;
            int winningProbability = 50;
            int noOfSpins = 5;
            Console.WriteLine("Guessing Number Game");
            Console.WriteLine("Enter your Name: ");
            string name = Console.ReadLine();
            Console.WriteLine($"Welcome Mr. {name} to the guessing game.");
            Console.WriteLine("Choose 5 numbers beteween 1 to 10.");
            int[] nums = new int[noOfSpins];
            for(int i=0; i<noOfSpins; i++)
            {
                Console.Write($"Enter number {i + 1}: ");
                int num = int.Parse(Console.ReadLine());

                if (num < 1 || num > 10)
                {
                    Console.WriteLine("Please enter a number between 1 and 10.");
                    i--;
                }
                else
                {
                    nums[i] = num;
                }
            }
            Console.WriteLine("Your Choosen Numbers are:");
            foreach(int i in nums)
            {
                Console.Write(i + ", ");
            }
        }
    }
}
