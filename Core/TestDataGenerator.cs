using TestDataToolkit.Models;

namespace TestDataToolkit.Core
{
    public static class TestDataGenerator
    {
        private static readonly Random _rand = new();

        public static GeneratedData Generate(TestDataOptions options)
        {
            var profile = new UserProfile
            {
                Username = GenerateUsername(),
                Email = GenerateEmail(),
                Level = _rand.Next(options.MinLevel, options.MaxLevel + 1),
                IsPremium = options.AllowPremium && _rand.NextDouble() > 0.5,
                Region = options.Regions[_rand.Next(options.Regions.Length)]
            };

            return new GeneratedData
            {
                Profile = profile,
                SessionId = Guid.NewGuid(),
                Timestamp = DateTime.UtcNow
            };
        }

        private static string GenerateUsername()
        {
            string[] names = { "Alpha", "Nova", "Echo", "Rift", "Zen", "Pulse" };
            return names[_rand.Next(names.Length)] + _rand.Next(1000, 9999);
        }

        private static string GenerateEmail()
        {
            string[] domains = { "example.com", "testmail.com", "devmail.net" };
            return $"{GenerateUsername().ToLower()}@{domains[_rand.Next(domains.Length)]}";
        }
    }
}
