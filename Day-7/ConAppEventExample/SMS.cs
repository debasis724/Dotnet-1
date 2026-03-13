using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppEventExample
{
    public class SMS
    {
        public static void Send(object sender, OrderEventArgs e)
        {
            Console.WriteLine($"We have to send the SMS to {e.Mobile}");
        }
    }
}
