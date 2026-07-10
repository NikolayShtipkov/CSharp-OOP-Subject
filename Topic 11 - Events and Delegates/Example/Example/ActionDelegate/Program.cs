using System;

namespace ActionDelegate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Action noParameters = NoParameters;

            Action<int, string> withParameters = WithParameters;

            Action<int> voidDel = PrintNum;
            voidDel += SumNum;

            voidDel(5);

            Action<int, int> intPar = SumNumbers;

            intPar(123, 123);
        }

        public static void NoParameters()
        {
            Console.WriteLine("Action delegate with no parameters.");
        }

        public static void WithParameters(int age, string name)
        {
            Console.WriteLine($"Age: {age}, Name: {name}");
        }

        public static void PrintNum(int num)
        {
            Console.WriteLine(num);
        }

        public static void SumNum(int num)
        {
            Console.WriteLine(num + 10);
        }

        public static void SumNumbers(int a, int b)
        {
            Console.WriteLine(a + b);
        }
    }
}