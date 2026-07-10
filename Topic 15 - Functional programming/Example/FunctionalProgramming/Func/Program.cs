namespace Func
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Func<int, int> increment = a => ++a;

            int a = increment(1);
            int b = increment(a);

            Action<string, string> print = (name, age) => Console.WriteLine($"{name} is {age} years old");

            Func<int> rnd = () => 
            { 
                return new Random().Next(); 
            };

            int num = rnd();

            Predicate<int> isEven = x => x % 2 == 0;

            Func<int, int, int> sum = (x, y) => x + y;

            Display(sum, 50, 29);
        }

        public static void Display(Func<int, int, int> func, int a, int b)
        {
            Console.WriteLine(func(a, b));
        }
    }
}