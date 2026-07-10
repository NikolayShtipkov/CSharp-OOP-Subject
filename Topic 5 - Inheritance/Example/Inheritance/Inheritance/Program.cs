using System;

namespace Inheritance // Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student("asd", 23, 1);
            student.DisplayData();
        }

        public static Person GetInfo(Person person)
        {
            return person;
        }
    }
}