using System;
using System.Collections.Generic;
using System.Text;

namespace staticpractice
{
    internal class DataType
    {
        internal void PDataType()
        {
            int a = 10; // 4byte
            byte bt = 23; // 1byte
            float f = 1.45F; // 4byte
            double d = 5646.34; // 8byte
            bool b = true; // 1byte
            char c = 'A'; // 2byte
            string s = "Rohan";
            Console.WriteLine("a ={0}, bt ={1}, f = {2}, d = {3}, b = {4}, c ={5}, s = {6}", a, bt, f, d, b, c, s);
        }

        internal void DDataType()
        {
            Int32 a = 10; // 4byte
            Byte bt = 23; // 1byte
            //float f = 1.45F; // 4byte
            Double d = 5646.34; // 8byte
            Boolean b = true; // 1byte
            Char c = 'A'; // 2byte
            String s = "Rohan";
            Object o = 100; // 4byte
            Console.WriteLine("a ={0}, bt ={1}, d = {2}, b = {3}, c ={4}, s = {5}, o = {6}", a, bt, d, b, c, s, o);
        }
    }
}
