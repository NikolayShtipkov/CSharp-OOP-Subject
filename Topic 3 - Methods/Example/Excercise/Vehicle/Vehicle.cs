namespace Vehicle
{
    public class Vehicle
    {
        public static double DEFAULT_FUEL_CONSUMPTION = 1.25;
        public double fuelConsumption { get; set; }
        public double fuel { get; set; }
        public int horsePower { get; set; }

        public Vehicle(double fuel, int horsePower)
        {
            this.fuel = fuel;
            this.horsePower = horsePower;
            fuelConsumption = DEFAULT_FUEL_CONSUMPTION;
        }
        
        public void Drive(double kilometers)
        {
            fuel -= kilometers * fuelConsumption;
        }
    }
}
