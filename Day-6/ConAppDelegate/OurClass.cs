using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppDelegate
{
    public class OurClass
    {
        public static string Welcome(string name)
        {
            return "Welcome to Delegate Mr. " + name;
        }
        public string Display(string msg)
        {
            return "Here is message for you." + msg;
        }
    }
}
