using System;

namespace SumTrick
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new() { 1, 2, 3, 4};

            for (int i = 0; i < list.Count; i++)
            {
                if (i == list.Count - 1)
                {
                    break;
                }

                list[i] = list[i] + list[(list.Count - 1)];
                list.RemoveAt(list.Count - 1);
            }

            Console.WriteLine(string.Join(", ", list));
        }
    }
}
