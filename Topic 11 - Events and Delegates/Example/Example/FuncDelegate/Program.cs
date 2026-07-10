using System;

namespace FuncDelegate 
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Func<int> func = ReturnNum;
            func += ReturnAnotherNum;

            var a = func();

            Console.WriteLine(a);

            Func<int, int, int> sumFunc = SumNumbers;
        }

        public static int ReturnNum()
        {
            Console.WriteLine("hi");

            return 123;
        }

        public static int ReturnAnotherNum()
        {
            return 5;
        }

        public static int SumNumbers(int a, int b)
        {
            return a + b;
        }
    }
}