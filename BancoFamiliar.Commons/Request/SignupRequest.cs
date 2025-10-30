using System.Text.Json.Serialization;

namespace BancoFamiliar.Commons.Request;

public sealed record class SignupRequest
{
    [property: JsonPropertyName("family_group")]
    public FamilyGroupInRequest? FamilyGroup { get; set; }

    [property: JsonPropertyName("person")] 
    public PersonInRequest Person { get; set; }
    
    [property: JsonPropertyName("user")] 
    public UserInRequest User { get; set; }
}