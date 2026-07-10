using System;

namespace Example 
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var guild = new Guild();
            var welcomer = new MemberWelcomer();
            var hall = new GuildHall();

            guild.AddMember("Pesho");
        }
    }
}