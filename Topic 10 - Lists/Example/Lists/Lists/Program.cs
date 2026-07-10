using System.Drawing;

namespace ConsoleApp54
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>() { 1, 2, 3, 4, 5 };

            for (int i = 0; i < list.Count - 1; i++)
            {
                list[i] += list[list.Count - 1];
                list.RemoveAt(list.Count - 1);
            }

            Console.WriteLine(string.Join(", ", list));
        }
    }
}