namespace EnumeratingAndComparing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Person> list = new()
            {
                new Person("pesho", 28),
                new Person("gosho", 24),
                new Person("ivan", 27),
                new Person("Ana", 23)
            };

            list.Sort(new PersonComparer());

            list.ForEach(p => Console.WriteLine(p.Name));
        }
    }
}