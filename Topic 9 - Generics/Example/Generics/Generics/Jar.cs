namespace Generics
{
    public class Jar<T>
    {
        public Stack<T> contents;

        public Jar()
        {
            contents = new Stack<T>();
        }

        public void Add(T item)
        {
            contents.Push(item);
        }

        public void Remove()
        {
            contents.Pop();
        }
    }
}
