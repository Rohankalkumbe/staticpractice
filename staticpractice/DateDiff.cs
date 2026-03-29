using System;
using System.Collections.Generic;
using System.Text;

namespace staticpractice
{
    internal class DateDiff
    {
        internal static void DateDifference() //Main Method
        {
            String date1 = "01012022";
            String date2 = "01012026";
            int d1 = Convert.ToInt32(date1);
            int d2 = Convert.ToInt32(date2);
            int y1 = d1 % 10000;
            int y2 = d2 % 10000;
            Console.WriteLine("Difference of Date in Year {0}", y2 - y1);
        }
    }
}
