using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    //public class OurGen<T>
    //{
    //    T ourFeild;
    //    public OurGen( T ourParam)
    //    {
    //        ourFeild = ourParam;
    //    }

    //    public void Display()
    //    {
    //        Console.WriteLine("Stored Value: " + ourFeild + " DataType: " + ourFeild.GetType());
    //    }
    //}
    public class OurGen<T, U> where T : class where U : struct
    {
        T ourField1;
        U ourField2;
        public OurGen(T ourField1, U ourField2)
        {
            this.ourField1 = ourField1;
            this.ourField2 = ourField2;
        }

        public void Display()
        {
            Console.WriteLine("Stored Value in FeildOne: " + ourField1 + " DataType: " + ourField1.GetType());
            Console.WriteLine("Stored Value in FeildTwo: " + ourField2 + " DataType: " + ourField2.GetType());
        }
    }
}
