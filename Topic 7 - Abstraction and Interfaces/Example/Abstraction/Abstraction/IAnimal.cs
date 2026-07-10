namespace Abstraction
{
    public interface IAnimal : IDog
    {
        public void DisplayData();

        public string Name { get; set; }

        public string RepresentData();
    }
}
