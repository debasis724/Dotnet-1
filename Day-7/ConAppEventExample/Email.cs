using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConAppEventExample
{
    public class Email
    {
        public static void Send(object sender, OrderEventArgs e)
        {
            Console.WriteLine($"We have to send the email to {e.Email}");
        }
    }
}
