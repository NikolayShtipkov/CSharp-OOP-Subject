using Encapsulation;
using System;

namespace MyApp // Encapsulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person = new("pesho", 20, 500);

            person.IncreaseSalary(500);

            Console.WriteLine(person.ToString());

            //List<Person> list = new List<Person>();

            //int count = Convert.ToInt32(Console.ReadLine());

            //for (int i = 0; i < count; i++)
            //{
            //    string input = Console.ReadLine();
            //    string[] inputArr = input.Split(' ');

            //    list.Add(new Person(inputArr[0], Convert.ToInt32(inputArr[1]), Convert.ToDouble(inputArr[2])));
            //}

            //foreach (Person person in list)
            //{
            //    if (person.Age > 25)
            //    {
            //        person.IncreaseSalary(200);
            //    }

            //    Console.WriteLine(person.ToString());
            //}
        }
    }
}