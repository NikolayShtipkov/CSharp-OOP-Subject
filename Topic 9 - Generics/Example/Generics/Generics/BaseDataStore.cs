namespace Generics
{
    public class BaseDataStore<T> where T : Person
    {
        public T Data { get; set; }
    }
}
