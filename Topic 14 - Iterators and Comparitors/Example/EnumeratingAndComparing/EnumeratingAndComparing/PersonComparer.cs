namespace EnumeratingAndComparing
{
    public class PersonComparer : IComparer<Person>
    {
        public int Compare(Person? left, Person? right)
        {
            return left.Name.CompareTo(right.Name);
        }
    }
}
