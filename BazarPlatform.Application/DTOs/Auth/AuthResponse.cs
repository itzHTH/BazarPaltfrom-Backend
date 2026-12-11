namespace BazarPlatform.Application.DTOs.Auth;

public class AuthResponse
{
    public bool IsAuthenticated { get; set; }
    public string Email { get; set; } = string.Empty;
    public IList<string> Roles { get; set; } =  new List<string>();
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresOn { get; set; }
    public string RefreshToken { get; set; } =  string.Empty;
    public DateTime RefreshTokenExpiresOn { get; set; }
}