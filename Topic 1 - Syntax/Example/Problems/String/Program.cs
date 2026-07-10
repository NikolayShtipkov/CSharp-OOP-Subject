using System;

namespace String // Separate input string into from camel case into words.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string? input = Console.ReadLine();

            string result = "";
            int start = 0;

            for (int i = 0; i < input.Length; i++)
            {
                if (char.IsUpper(input[i]))
                {
                    result += $"{input.Substring(start, i - start)}, ";
                    start = i;
                }

                if (i == input.Length - 1)
                {
                    result += $"{input.Substring(start, input.Length - start)}";
                }
            }
            
            Console.WriteLine(result);
        }
    }
}