using Polymorphism;

namespace MyProject;
class Program
{
    static void Main(string[] args)
    {
        MathOperation operation = new MathOperation();

        operation.Add(2, 4);
        operation.Add(3, 5, 5, 6);

        Console.WriteLine(operation.sum);

        Person person = new Person();
        person.DisplayData("asd");
    }
}
