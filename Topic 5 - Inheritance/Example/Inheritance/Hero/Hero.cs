namespace Hero
{
    public class Hero
    {
        public string Username { get; set; }
        public int Level { get; set; }

        protected string role;

        public Hero(string username, int level)
        {
            Username = username;
            Level = level;
        }

        public override string ToString()
        {
            return $"{Username}, is level {Level} {role}";
        }
    }
}
