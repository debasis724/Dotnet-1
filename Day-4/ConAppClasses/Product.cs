using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppClasses
{
    class Product
    {
        public int PId { get; set; }
        public string PName { get; set; }
        public double PPrice { get; set; }
        public DateTime MfgDate { get; set; }
        
        public static Double GST { get; set; }
    }
}
