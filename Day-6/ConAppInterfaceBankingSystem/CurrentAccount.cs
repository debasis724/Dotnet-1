using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppInterfaceBankingSystem
{
    public class CurrentAccount : IAccount
    {
        double currentBal;

        public CurrentAccount()
        {
            currentBal = 56000.50;
        }
        public double Balance => currentBal;

        public double Deposit( double Amount)
        {
            currentBal += Amount;
            Console.WriteLine("Transaction Success.");
            return currentBal;
        }
        public double WithDraw(double Amount)
        {
            if (currentBal >= Amount)
            {
                currentBal -= Amount;
                Console.WriteLine("Transaction Success.");
            }
            else
            {
                Console.WriteLine("Transcaction Failed.");
            }
            return currentBal;
        }
    }
}
