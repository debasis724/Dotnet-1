using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppClasses
{
    public class AppDev:Dev
    {
        string osType;

        public AppDev()
        {
            Console.WriteLine("App Developer Constructor ");
            osType = "Unknown";
        }

    }
}
