using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConAppInterface
{
    public class OurDriveClass : IOurInterface
    {
        int id;

        public OurDriveClass()
        {
            id = 10;
        }
        public int MyProperty { get => id; set => id = value; }

        public void Display()
        {
            Console.WriteLine("Drive class: " + id);
        }
    }
}
