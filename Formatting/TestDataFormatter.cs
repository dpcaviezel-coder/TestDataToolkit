using TestDataToolkit.Models;

namespace TestDataToolkit.Formatting
{
    public static class TestDataFormatter
    {
        public static string Format(GeneratedData data)
        {
            return
                "=== GENERATED TEST DATA ===\n" +
                $"Username:   {data.Profile.Username}\n" +
                $"Email:      {data.Profile.Email}\n" +
                $"Level:      {data.Profile.Level}\n" +
                $"Premium:    {data.Profile.IsPremium}\n" +
                $"Region:     {data.Profile.Region}\n" +
                $"SessionId:  {data.SessionId}\n" +
                $"Timestamp:  {data.Timestamp:O}";
        }
    }
}
