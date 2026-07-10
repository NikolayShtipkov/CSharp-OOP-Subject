using System;

namespace ReversNegatives
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new() { -10, -5, -7, -9, -33, -50};
            List<int> output = new();

            foreach (int i in list)
            {
                if (i >= 0)
                {
                    output.Add(i);
                }
            }

            if (output.Count > 0)
            {
                output.Reverse();
                Console.WriteLine(string.Join(", ", output));
            } 
            else 
            {
                Console.WriteLine("empty");
            }
        }
    }
}
