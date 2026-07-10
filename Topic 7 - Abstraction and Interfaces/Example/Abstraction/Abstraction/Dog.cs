namespace Abstraction
{
    public class Dog : Animal, IDog
    {
        public void Bark()
        {
            throw new NotImplementedException();
        }

        public override void RepresentData()
        {
            throw new NotImplementedException();
        }

        public override void DisplayData()
        {
            base.DisplayData();
        }
    }
}
