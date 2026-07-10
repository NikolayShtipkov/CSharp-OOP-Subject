using Person;
using System;

namespace MyApp // Person class with Child class sub-class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Child child = new Child("pesho", 23);

            Console.WriteLine(child.ToString());
        }
    }
}