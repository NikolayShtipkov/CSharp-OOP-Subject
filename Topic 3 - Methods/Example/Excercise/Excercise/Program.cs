using System;

namespace MyApp // Note: actual namespace depends on the project name.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string input = Console.ReadLine();
            //MiddleCharacters(input);

            NxNMatrix(3);
        }

        static void MiddleCharacters(string input)
        {
            if (input.Length % 2 == 0)
            {
                int half = input.Length / 2;
                char a = input[half - 1];
                char b = input[half];

                Console.WriteLine(a.ToString() + b.ToString());

                return;
            }

            int oddHlaf = (input.Length - 1) / 2;
            Console.WriteLine(input[oddHlaf]);
        }

        static void NxNMatrix(int n)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{n} ");
                }

                Console.WriteLine();
            }
        }
    }
}