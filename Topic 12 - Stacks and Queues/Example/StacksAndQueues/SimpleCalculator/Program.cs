using System;

namespace SimpleCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> stack = new();

            while (true)
            {
                string input = Console.ReadLine();

                if (input == "") break;

                stack.Push(input);
            }

            stack.Reverse();
            int sum = Convert.ToInt32(stack.Pop());

            while (stack.Count > 0)
            {
                string op = stack.Pop();
                string num = stack.Pop();

                if (op == "+")
                {
                    sum += Convert.ToInt32(num);
                }
                else
                {
                    sum -= Convert.ToInt32(num);
                }
            }

            Console.WriteLine(sum);
        }
    }
}
