namespace Inheritance
{
    public class Person
    {
        public string name;
        public int age;

        public int code;

        protected int id;

        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public virtual void DisplayData()
        {
            Console.WriteLine($"{name} is {age} years old.");
        }
    }
}
