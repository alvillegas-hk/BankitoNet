using System.Text.Json.Serialization;

namespace BancoFamiliar.Commons.Request;

public sealed record class FamilyGroupInRequest
{
    // Si viene Id => se une a ese grupo; si es null => se crea uno nuevo
    [property: JsonPropertyName("id")] 
    public string? Id { get; set; }
    
    [property: JsonPropertyName("name")]         
    public string? Name{ get; set; }
    
    [property: JsonPropertyName("max_members")]  
    public int? MaxMembers { get; set; }
}