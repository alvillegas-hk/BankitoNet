using System.Text.Json.Serialization;
using BancoFamiliar.Commons.Enums;

namespace BancoFamiliar.Commons.Request;

public class UserInRequest
{
    [property: JsonPropertyName("email")] 
    public string Email { get; set; }
    [property: JsonPropertyName("user_name")]
    public string UserName { get; set; }

    [property: JsonPropertyName("password")]
    public string Password { get; set; }

    [property: JsonPropertyName("role")]
    public Role? Role { get; set; } // default en service si null (p.ej. Role.user)

    [property: JsonPropertyName("priority")]
    public int? Priority { get; set; } // default en service si null (p.ej. 10)
}