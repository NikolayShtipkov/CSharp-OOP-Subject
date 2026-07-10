using System;

namespace asd
{
    class Program
    {
        static void Main(string[] args)
        {
            //for (int i = 0; i < 10; i++)//declare iterator, condition and incriminator
            //{
            //    Console.WriteLine(i);
            //}

            int counter = 0;

            //while (counter < 10)
            //{
            //    Console.WriteLine(counter);
            //    counter++;
            //}

            string[] arr = { "asd", "asd", "das", "sas" };

            foreach (string element in arr)
            {
                Console.WriteLine(element);
            }

            //do
            //{
            //    Console.WriteLine("Hi!");
            //} while (false);
        }
    }
}