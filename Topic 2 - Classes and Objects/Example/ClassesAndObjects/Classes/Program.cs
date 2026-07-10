using Objects;
using System;

namespace Classes // Classes and objects example
{
    public class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("toyota", "camry", 90);

            car.CarInfo(1999);

            Car.ExplainClass();
        }
    }
}