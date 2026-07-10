namespace Objects
{
    public class Car
    {
        public static string className = "Car class";

        public static void ExplainClass()
        {
            Console.WriteLine("This class refers to real life cars.");
        }

        public int[] tires;

        private string? brand;

        public Car(string brand, string model)
        {
            this.brand = brand;
            this.model = model;
            horsePower = 90;
        }

        public Car(string brand, string model, int horsePower)
        {
            this.brand = brand;
            this.model = model;
            this.horsePower = horsePower;
        }

        public Car()
        {
            brand = "asd";
            model = "asd";
            tires = new int[4];
        }

        
        public string Brand { get { return brand; } set { brand = value; } }

        private string? model;
        public string Model { get { return model; } set { model = value; } }

        private int horsePower;
        public int HorsePower { get { return horsePower; } set { horsePower = value; } }

        public void CarInfo()
        {
            Console.WriteLine($"The car is: {brand} {model} – {horsePower} HP.");
        }

        public void CarInfo(string year)
        {
            Console.WriteLine($"The car is: {brand} {model} – {horsePower} HP. Year - {year}");
        }

        public int CarInfo(int year)
        {
            Console.WriteLine($"The car is: {brand} {model} – {horsePower} HP. Year - {year}");

            return 1;
        }
    }
}
