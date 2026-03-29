using System;
using System.Collections.Generic;
using System.Text;

namespace staticpractice
{
    internal class SumDateDigit
    {
        internal static void SumDate()
        {
            String date1 = "31102003";
            int d1 = Convert.ToInt32(date1);

            int Sum = 0;
            while (d1 != 0)
            {
                int First = d1 % 10; // 3
                d1 = (int)(d1 / 10); // 3110200
                Sum = Sum + First;
            }

            Console.WriteLine("Total Sum is {0}", Sum);




            /*int first = d1 % 10; // 3
            d1 = (int)(d1 / 10); //3110200
            int second = d1 % 10; // 0
            d1 = (int)(d1 / 10); // 311020
            int third = d1 % 10; // 0
            d1 = (int)(d1 / 10); // 31102
            int fourth = d1 % 10; // 2
            d1 = (int)(d1 / 10); // 3110
            int fifth = d1 % 10; // 0
            d1 = (int)(d1 / 10); // 311
            int six = d1 % 10;  // 1
            d1 = (int)(d1 / 10); // 31
            int seven = d1 % 10; // 1
            d1 = (int)(d1 / 10); // 3
            int eight = d1; // 3 

            Console.WriteLine(first + second + third + fourth +fifth + six + seven + eight); */
        }
    }
}
