namespace Encapsulation
{
    public class Person
    {
        public string Name { get; private set; }
        public int Age { get; private set; }
        public double Salary { get; private set; }

        public Person(string name, int age, double salary)
        {
            if (name.Length < 3)
            {
                Name = "xxx";
            }
            else
            {
                Name = name;
            }

            if (age < 18)
            {
                Age = 18;
            }
            else
            {
                Age = age;
            }

            if (salary < 460)
            {
                Salary = 460;
            }
            else
            {
                Salary = salary;
            }
        }

        public void IncreaseSalary(double bonus)
        {
            if (bonus < 0)
            {
                return;
            }

            Salary += bonus;
        }

        public override string ToString()
        {
            return $"{Name}, is {Age} years old, salary: {Salary}";
        }
    }
}
