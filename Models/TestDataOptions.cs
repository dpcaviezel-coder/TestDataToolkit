namespace TestDataToolkit.Models
{
    public class TestDataOptions
    {
        public int MinLevel { get; set; } = 1;
        public int MaxLevel { get; set; } = 100;
        public bool AllowPremium { get; set; } = true;
        public string[] Regions { get; set; } = { "NA", "EU", "AS", "SA" };
    }
}
