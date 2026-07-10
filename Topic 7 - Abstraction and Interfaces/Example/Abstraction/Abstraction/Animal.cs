namespace Abstraction
{
    public abstract class Animal : IAnimal, IDog
    {
        protected int id;
        public string name;

        public string Name { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public virtual void DisplayData()
        {
            Console.WriteLine($"{name} and id of {id}");
        }

        public abstract void RepresentData();

        string IAnimal.RepresentData()
        {
            throw new NotImplementedException();
        }

        public void Bark()
        {
            throw new NotImplementedException();
        }
    }
}
