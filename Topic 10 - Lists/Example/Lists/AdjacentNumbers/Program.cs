using System;

namespace AdjacentNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new() { 5, 4, 2, 1, 1, 4 };

            for (int i = 0; i < list.Count - 1; i++)
            {
                int j = i + 1;
                if (list[i] == list[j])
                {
                    list[i] = list[i] + list[j];
                    list.RemoveAt(j);

                    i = -1;
                }
            }

            Console.WriteLine(string.Join(", ", list));
        }
    }
}