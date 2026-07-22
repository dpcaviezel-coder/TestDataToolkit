using TestDataToolkit.Models;
using TestDataToolkit.Core;
using TestDataToolkit.Formatting;

namespace TestDataToolkit.Examples
{
    public static class BasicTestDataExample
    {
        public static void Run()
        {
            var options = new TestDataOptions
            {
                MinLevel = 1,
                MaxLevel = 50,
                AllowPremium = true,
                Regions = new[] { "NA", "EU" }
            };

            var data = TestDataGenerator.Generate(options);

            Console.WriteLine(TestDataFormatter.Format(data));
        }
    }
}
