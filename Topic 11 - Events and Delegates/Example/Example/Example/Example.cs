namespace Example
{
    internal class Example
    {
        public delegate void DoSomething(int num);

        public EventHandler Smthing;

        public Action<int> Action;

        public Func<int> Func;

        public DoSomething Something;

        public Example()
        {
            Something = FunctionOne;

            if(Something != null) Something(123);

            Something = FunctionTwo;

            Something?.Invoke(123); // null propagation operator
        }

        private void FunctionOne(int num)
        {
            Console.WriteLine($"Function 1 called with value: {num}");
        }

        private void FunctionTwo(int num)
        {
            Console.WriteLine($"Function 2 called with value: {num}");
        }
    }
}
