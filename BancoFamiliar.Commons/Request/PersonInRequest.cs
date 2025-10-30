using System.Text.Json.Serialization;

namespace BancoFamiliar.Commons.Request;

public class PersonInRequest
{
    [property: JsonPropertyName("first_name")]     
    public string FirstName { get; set; }
    [property: JsonPropertyName("last_name")]      
    public  string LastName { get; set; }
    [property: JsonPropertyName("document_number")] 
    public string DocumentNumber { get; set; }
    [property: JsonPropertyName("birth_date")]      
    public DateOnly? BirthDate { get; set; }
}