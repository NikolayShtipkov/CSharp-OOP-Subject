using System;

namespace Events
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var player = new Player 
            { 
                Id = 1,
                Name = "Pesho",
                Health = 100,
            };

            player.OnHealthChanged += PlayerOnHealthChanged;
            player.OnHealthChanged += PlayerIsDead;
        }

        private static void PlayerIsDead(object? sender, int e)
        {
            var player = (Player)sender;
            if (player.Health <= 0)
            {
                Console.WriteLine($"Game is over for {player.Name}");
            }
        }

        private static void PlayerOnHealthChanged(object? sender, int health)
        {
            var player = (Player)sender;
            Console.WriteLine($"{player.Name} health changed to: {health}");
        }
    }
}
