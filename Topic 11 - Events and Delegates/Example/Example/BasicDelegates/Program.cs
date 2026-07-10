using System;
using System.Threading.Channels;

namespace BasicDelegates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StringDelegate strDel = GetString;

            Console.WriteLine(strDel("asd"));

            //VoidDelegate myDelegate = PrintInteger;
            //myDelegate += SumInteger;

            //myDelegate(123);
            //myDelegate.Invoke(123);
            //myDelegate?.Invoke(123);
        }

        public static string GetString(string text) 
        {
            return text;
        }

        public static void PrintInteger(int num)
        {
            Console.WriteLine(num);
        }

        public static void SumInteger(int num)
        {
            Console.WriteLine(num + 10);
        }

        public static void PrintString(string name)
        {
            Console.WriteLine(name);
        }

        public static void PassDelegate(Delegate del)
        {
            del.DynamicInvoke(123);
        }
    }
}
