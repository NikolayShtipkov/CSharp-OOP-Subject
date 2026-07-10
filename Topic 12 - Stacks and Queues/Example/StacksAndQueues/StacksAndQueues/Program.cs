using System;

namespace StacksAndQueues 
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<int> queue = new();
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);
            queue.Enqueue(4);

            int result;
            bool exists = queue.TryPeek(out _);
            Console.WriteLine(exists);
        }
    }
}