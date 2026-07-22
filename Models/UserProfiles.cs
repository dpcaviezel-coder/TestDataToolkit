namespace TestDataToolkit.Models
{
    public class UserProfile
    {
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public int Level { get; set; }
        public bool IsPremium { get; set; }
        public string Region { get; set; } = "";
    }
}
