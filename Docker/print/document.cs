using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace print
{
    class document : IPrintable
    {
        public string PrintFormat => "PDF";

        public void print()
        {
            Console.WriteLine("Printing Document in " + PrintFormat + " format.");
        }
    }
}
