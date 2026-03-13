using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppInterfaceBankingSystem
{
    public class SavingsAccount : IAccount
    {
        double SavingBal;

        public SavingsAccount()
        {
            SavingBal = 25000.75;
        }
        double IAccount.Balance => SavingBal;

        double IAccount.Deposit(double Amount)
        {
            SavingBal += Amount;
            Console.WriteLine("Transaction Success.");
            return SavingBal;
        }

        double IAccount.WithDraw(double Amount)
        {
            if (SavingBal >= Amount)
            {
                if( SavingBal - Amount >= 10000)
                {
                    SavingBal -= Amount;
                    Console.WriteLine("Transaction Success.");
                }
                else
                {
                    Console.WriteLine("MAB is 10K for your Account.");
                    Console.WriteLine("Transcaction Failed.");
                }
            }
            else
            {
                Console.WriteLine("Transcaction Failed.");
            }
            return SavingBal;
        }
    }
}
