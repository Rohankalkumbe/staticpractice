// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

namespace staticpractice
{
    internal class Program
    {
        static int y = 100; // Global variable or static variable is called by class name
        int a = 10; // instance variable call by object through
        static void Main(string[] args)
        {
            //int y = 10; // Local variable
            //y = 20;  // Local Variable
            //Console.WriteLine("y is the static variable" + y);
            //Console.WriteLine("y is the static variable" + Program.y);
            //Program o = new Program();
            //Console.WriteLine("a is " + o.a);

            //A obj = new A();
            //obj.fun1();

            //A.fun();

            //const String CompanyName = "Loved Lingo";
            //Console.WriteLine(CompanyName);

            //Swap.SwapProgram();

            //BoxingExample example = new BoxingExample();
            //example.Boxingfun();
            //example.Unboxingfun2();

            //DataType dt = new DataType();
            //dt.PDataType();
            //dt.DDataType();

            DateDiff.DateDifference();
            SumDateDigit.SumDate();
        }
    }

}