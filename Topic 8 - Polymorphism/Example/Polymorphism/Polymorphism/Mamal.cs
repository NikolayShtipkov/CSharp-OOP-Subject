using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    public class Mamal
    {
        public int age;

        public void DisplayData()
        {
            Console.WriteLine("This is a mamal");
        }
        
        public virtual void DisplayData(string mamal)
        {
            Console.WriteLine($"this is a {mamal}");
        }

        public void DisplayData(int age)
        {
            Console.WriteLine($"this is {age}");
        }
    }
}
