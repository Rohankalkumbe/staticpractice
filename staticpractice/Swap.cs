using System;
using System.Collections.Generic;
using System.Text;

namespace staticpractice
{
    internal class Swap
    {
        static int a = 10, b = 20;
        internal static void SwapProgram() // method
        {
            int temp = a;
            a = b;
            b = temp;
            Console.WriteLine("Value of a = {0} and b = {1}", a, b);

        }
    }
}
