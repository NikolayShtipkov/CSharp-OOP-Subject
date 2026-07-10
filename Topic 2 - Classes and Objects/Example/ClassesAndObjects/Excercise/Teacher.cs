namespace Excercise
{
    public class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Subject { get; set; }
        public Student[] Students { get; set; }
    }
}
