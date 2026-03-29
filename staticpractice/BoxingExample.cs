using System;
using System.Collections.Generic;
using System.Text;

namespace staticpractice
{
    internal class BoxingExample
    {
        internal void Boxingfun()
        {
            int a = 10;
            object o;
            o = a;
            Console.WriteLine(o);
        }
        internal void Unboxingfun2()
        {
            object o = 10;
            int a = (int)o;
            Console.WriteLine(o);
        }
    }
}
