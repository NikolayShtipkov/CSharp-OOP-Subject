namespace Salary
{
    public class Person
    {
        private string name;
        private int age;
        private double salary;

        public Person(string name, int age, double salary)
        {
            this.name = name;
            this.age = age;
            this.salary = salary;
        }

        public void IncreaseSalary(double bonus)
        {
            salary += bonus;
        }

        public override string ToString()
        {
            return $"{name}, age: {age}, salary: {salary}.";
        }
    }
}
