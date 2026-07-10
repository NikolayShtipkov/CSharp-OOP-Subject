using System;

namespace SetsAndMaps
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, List<float>> input = new();
            SortedDictionary<string, float> output = new();

            foreach (var item in input)
            {
                float total = 0;
                foreach (var f in item.Value)
                {
                    total += f;
                }

                float average = total / item.Value.Count;
                output.Add(item.Key, average);
            }

            Console.ReadLine();
        }
    }
}