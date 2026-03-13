using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace print
{
    interface IPrintable
    {
        public string PrintFormat { get; }

        public void print();
    }
}
