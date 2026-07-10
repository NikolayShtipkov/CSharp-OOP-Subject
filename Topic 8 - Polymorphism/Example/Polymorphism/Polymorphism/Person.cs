namespace Polymorphism
{
    public class Person : Mamal
    {
        public string name;

        public override void DisplayData(string name)
        {
            Console.WriteLine($"this is a person {name}");
        }
    }
}
