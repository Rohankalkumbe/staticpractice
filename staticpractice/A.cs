using System;
using System.Collections.Generic;
using System.Text;

namespace staticpractice
{
    internal class A
    {
        internal static void fun()
        {
            int a = 10; //static variable call by class name
            Console.WriteLine(a);
        }
        internal void fun1()
        {
            int b = 100; //instance Variable call by object through
            Console.WriteLine(b); 
        }

    }
}
