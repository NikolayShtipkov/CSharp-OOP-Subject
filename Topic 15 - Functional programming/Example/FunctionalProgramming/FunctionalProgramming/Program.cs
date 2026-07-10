namespace FunctionalProgramming
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var movies = new List<Movie> 
            { 
                new Movie { Name = "Godfather", Rating = 9 },
                new Movie { Name = "Fast", Rating = 7 },
                new Movie { Name = "300", Rating = 8 },
                new Movie { Name = "Brave", Rating = 10 },
            };

            //movies.Sort((m, n) => m.Name.CompareTo(n.Name));
            //movies.ForEach(m => Console.WriteLine(m.Name));

            bool highRatingMovies = movies.All(m => m.Rating > 7);

            List<string> movieNames = movies.Select(x => x.Name).ToList();

            var movie = movies.First(m => m.Name == "Fast");

            List<int> nums = new() { 1, 2, 3, 4, 5, 6, 7, 9, 20 };
            var overFive = nums.Where(n => n > 5).ToList();
            //overFive.ForEach(n => Console.WriteLine(n));

            //foreach (var num in nums)
            //{
            //    if (num > 5)
            //    {
            //        overFive.Add(num);
            //    }
            //}

            var collection = movies
                .Where(m => m.Name.Length > 3 && m.Rating > 8)
                .OrderBy(m => m.Rating)
                .ToList();

            collection.ForEach(item => Console.WriteLine(item.Name));
        }
    }
}