using System;

namespace DecimalToBinary
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Enter a decimal number: ");
            if (int.TryParse(Console.ReadLine(), out int decimalNumber))
            {
                string binaryRepresentation = ConvertToBinary(decimalNumber);
                Console.WriteLine($"Binary representation: {binaryRepresentation}");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid decimal number.");
            }
        }

        static string ConvertToBinary(int decimalNumber)
        {
            Stack<int> binaryStack = new Stack<int>();

            // Special case for 0
            if (decimalNumber == 0)
            {
                binaryStack.Push(0);
            }
            else
            {
                // Convert decimal to binary using a stack
                while (decimalNumber > 0)
                {
                    int remainder = decimalNumber % 2;
                    binaryStack.Push(remainder);
                    decimalNumber /= 2;
                }
            }

            // Build the binary representation from the stack
            return string.Join("", binaryStack);
        }
    }
}
