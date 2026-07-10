namespace Example
{
    public class Guild
    {
        private readonly List<string> _members = new();

        public static Action<string> NewMemberAdded;

        public void AddMember(string memberName)
        {
            _members.Add(memberName);

            NewMemberAdded?.Invoke(memberName);
        }
    }

    public class MemberWelcomer
    {
        public MemberWelcomer()
        {
            Guild.NewMemberAdded += WelcomeMember;
            Guild.NewMemberAdded("Jason Storey");
        }

        public void WelcomeMember(string memberName)
        {
            Console.WriteLine($"Welcome {memberName}");
        }
    }

    public class GuildHall 
    {
        public void AddBedroom(string memberName)
        {
            Console.WriteLine($"A room was added to the guild hall for {memberName}");
        }
    }
}
