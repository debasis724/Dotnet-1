using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppInterfaceBankingSystem
{
    public interface IAccount
    {
        double Balance { get; }
        double Deposit( double Amount );
        double WithDraw( double Amount );
    }
}
