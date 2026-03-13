// See https://aka.ms/new-console-template for more information
using System.Xml.Serialization;

Console.WriteLine("Hello, World!");
List<string> listDays = new List<string> { "Sunday", "Monday", "Tuesday", "WedenesDay", "Thursday", "Friday", "Saturday"};
List<string> fruits = new List<string> { "Apple", "Orange", "Mango", "Banana", "Grapes" };
string choice;
do
{
    Console.WriteLine("Choose what you wanna learn today: ");
    Console.WriteLine("1. Tabel 2. WeekDays 3. Fruits");
    int op = int.Parse(Console.ReadLine());
    switch (op)
    {
        case 1:
            {
                Console.WriteLine("ENter Number to find out table");
                int num = int.Parse(Console.ReadLine());
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine($"{num} * {i} = {num * i}");
                    Thread.Sleep(999);
                }
                break;
            }
        case 2:
            {
                foreach (string word in listDays)
                {
                    Console.WriteLine(word);
                    Thread.Sleep(999);
                }
                break;
            }
        case 3:
            {
                foreach (string s in fruits)
                {
                    Console.WriteLine(s);
                    Thread.Sleep(999);
                }
                break;
            }
        default:
            {
                Console.WriteLine("Invalid Operation");
                break;
            }
    }
    Console.WriteLine("Do you wanna continue press y");
    choice = Console.ReadLine().ToLower();
}
while (choice == "y");