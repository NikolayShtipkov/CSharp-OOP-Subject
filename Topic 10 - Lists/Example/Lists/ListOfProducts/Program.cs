using System;

namespace ListOfProducts
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = Console.ReadLine();
            List<string> products = input.Split(' ').ToList();
            products.Sort();

            int count = 1;

            foreach (string product in products)
            {
                Console.WriteLine($"{count}. {product}");

                count++;
            }
        }
    }
}