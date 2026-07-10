using System;
using System.Drawing;

namespace Array // Read an array and then reverse it
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int length = Convert.ToInt32(Console.ReadLine());

            int[] arr = new int[length];

            for (int i = 0; i < length; i++) 
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            // show split method

            int temp = 0;

            for (int i = 0; i < length / 2; i++)
            {
                temp = arr[i];
                arr[i] = arr[length - 1 - i];
                arr[length - 1 - i] = temp;
            }

            foreach (int i in arr)
            {
                Console.Write(i + ", ");
            }
        }
    }
}