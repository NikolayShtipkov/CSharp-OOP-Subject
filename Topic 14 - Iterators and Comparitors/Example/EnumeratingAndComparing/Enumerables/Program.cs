using System;

namespace Enumerables 
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3 };

            foreach (int i in arr)
            {
                Console.WriteLine("i is: " + i);
            }

            var enumerator = arr.GetEnumerator();

            while (enumerator.MoveNext())
            {
                Console.WriteLine("Enumerator instance is: " + enumerator.Current);
            }

            var infinateEnumerable = new InfinateEnumerable();
            foreach (int i in infinateEnumerable)
            {
                Console.WriteLine(i);
            }

            enumerator = infinateEnumerable.GetEnumerator();

            while (enumerator.MoveNext())
            {
                Console.WriteLine(enumerator.Current);
            }
        }
    }
}