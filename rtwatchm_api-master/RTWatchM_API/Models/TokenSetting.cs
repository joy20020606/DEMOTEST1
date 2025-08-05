namespace RTWatchM_API.Models
{
    public class TokenSetting
    {
        public string Issuer { get; set; } = "Femet";
        public string Audience { get; set; } = "Femet";
        public string Key { get; set; }
        public TimeSpan ExpirationTime { get; set; }

        public TimeSpan RefreshTokenExpirationTime { get; set; }
    }
}
