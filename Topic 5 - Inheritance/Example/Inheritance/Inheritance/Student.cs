namespace Inheritance
{
    public sealed class Student : Person
    {
        public int studentId;
        public string code;

        public Student(string name, int age, int studentId) : base(name, age)
        {
            this.studentId = studentId;
        }

        public void CheckCode()
        {
            this.code = string.Empty;
            base.code = 1;
        }

        public sealed override void DisplayData()
        {
            Console.WriteLine($"This student is called {name}, and he is {age} years old");
        }
    }
}
