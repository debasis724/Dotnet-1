using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace print
{
    class Image : IPrintable
    {
        public string PrintFormat => "JPEG";

        public void print()
        {
            Console.WriteLine("Printing Image in " + PrintFormat + " format.");
        }
    }
}
