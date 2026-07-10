using System;

namespace Abstraction // Note: actual namespace depends on the project name.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dog dog = new Dog();
            dog.name = "test";

            dog.DisplayData();
        }
    }
}