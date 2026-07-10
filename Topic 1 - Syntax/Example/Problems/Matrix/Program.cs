namespace Matrix // Sum the diagonals of 2 dimention array
{ 
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] matrix = new int[3, 3];

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.WriteLine($"Enter value for row: {i}, col: {j}");
                    int num = Convert.ToInt32(Console.ReadLine());
                    matrix[i, j] = num;
                }
            }

            int sum = 0;

            for (int i = 0; i < 3; i++)
            {
                if (i == 1)
                {
                    sum += matrix[i, i];
                    continue;
                }

                sum += matrix[i, 0] + matrix[i, 2];
            }

            Console.WriteLine($"Diagonal sum is: {sum}");
        }
    }
}