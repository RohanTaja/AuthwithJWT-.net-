namespace Authorization.Model
{
    public class TokenRefreshDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
