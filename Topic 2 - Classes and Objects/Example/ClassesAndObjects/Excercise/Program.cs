using Excercise;
using System;

namespace Classes // Excercise: Create a teacher and student classes
{
    public class Program
    {
        static void Main(string[] args)
        {
            Student a = new Student()
            {
                Id = 1,
                Name = "Test",
                OverallGrade = 5
            };

            Student b = new Student() { Id = 2, };

            Teacher teacher = new Teacher()
            {
                Id = 3,
                Name = "Testov",
                Subject = "Math",
                Students = new Student[] { a, b }
            };

            a.Teachers = new Teacher[] { teacher };

            Console.WriteLine(a.Teachers[0].Subject);
        }
    }
}