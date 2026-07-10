namespace Polymorphism
{
    public class MathOperation
    {
        public int sum = 0;

        public void Add(int a, int b)
        {
            sum += a + b;
        }

        public void Add(int a, int b, int c)
        {
            sum += a + b + c;
        }

        public void Add(int a, int b, int c, int d)
        {
            sum += a + b + c + d;
        }
    }
}
