namespace Rotation // Read an array and rotator and rotate the array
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

            Console.WriteLine("How many rotations: ");
            int rotations = Convert.ToInt32(Console.ReadLine());
            int[] result = new int[length];

            for (int i = 0; i < length; i++)
            {
                int newIndex = (i + rotations) % length;
                result[newIndex] = arr[i];
            }

            foreach (int value in result)
            {
                Console.Write($"{value} ");
            }
        }
    }
}