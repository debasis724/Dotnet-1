using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppInterfaceBankingSystem
{
    public class ATM
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to ATM");
            Console.WriteLine("Choose Account Type: 1 - Savings 2 - Current");
            int acType = int.Parse(Console.ReadLine());
            IAccount account;
            switch (acType)
            {
                case 1:
                    {
                        account = new SavingsAccount();
                        break;
                    }
                case 2:
                    {
                        account = new CurrentAccount();
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Invalid Choice");
                        return;
                    }
            }
            Console.WriteLine("Choose Transaction: 1 - Balance 2 - Deposit 3 - WithDraw");
            int op = int.Parse(Console.ReadLine());
            switch (op)
            {
                case 1:
                    {
                        Console.WriteLine("Balance is: " + account.Balance);
                        break;
                    }
                case 2:
                    {
                        Console.WriteLine("How much would you like to deposit?");
                        double depo = double.Parse(Console.ReadLine());
                        account.Deposit(depo);
                        Console.WriteLine("Balance After Deposit is: " + account.Balance);
                        break;
                    }
                case 3:
                    {
                        Console.WriteLine("How much would you like to WithDraw?");
                        double withdraw = double.Parse(Console.ReadLine());
                        account.WithDraw(withdraw);
                        Console.WriteLine("Balance After WithDraw is: " + account.Balance);
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Invalid Choice");
                        return;
                    }
            }
            Console.ReadKey();
        }
    }
}
