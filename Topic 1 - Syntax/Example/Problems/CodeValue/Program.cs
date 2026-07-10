using System;

namespace CodeValue // Get string code values
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] input = Console.ReadLine().Split(' ');

            for (int i = 0; i < input.Length; i++)
            {
                int sum = 0;

                for (int j = 0; j < input[i].Length; j++)
                {
                    sum += (int)input[i][j];
                }

                Console.WriteLine($"ASCII value sum of {input[i]} is {sum}");
            }
        }
    }
}