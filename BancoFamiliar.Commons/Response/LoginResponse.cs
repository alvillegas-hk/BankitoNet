using BancoFamiliar.Commons.Models;

namespace BancoFamiliar.Commons.Response;

public class LoginResponse
{
    public string AccessToken { get; set; }
    public string TokenType { get; set; }
    public string RefreshToken { get; set; }
    public int ExpiresIn { get; set; }
    public User User { get; set; }
    public List<string> Roles { get; set; }
}