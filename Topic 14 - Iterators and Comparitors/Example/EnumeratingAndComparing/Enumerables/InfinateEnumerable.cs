using System.Collections;
using System.Xml.Linq;

namespace Enumerables
{
    public class InfinateEnumerable : IEnumerable<int>
    {
        int[] myData = {1, 2, 3, 4};

        public IEnumerator<int> GetEnumerator()
        {
            return new InfinateEnumerator(myData);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return new InfinateEnumerator(myData);
        }
    }

    public class InfinateEnumerator : IEnumerator<int>
    {
        public int Current { get; private set; }

        object IEnumerator.Current => Current;

        private int[] MyValues;

        private int myIndex = -1;

        public InfinateEnumerator(int[] values)
        {
            MyValues = values;
        }

        public void Dispose()
        {
            MyValues = null;
        }

        public bool MoveNext()
        {
            myIndex++;
            if (MyValues.Length <= myIndex)
            {
                return false;
            }

            Current = MyValues[myIndex];

            return true;
        }

        public void Reset()
        {
            Current = -1;
        }
    }
}
