namespace BancoFamiliar.Commons.Models;

public class Person
{
    public Ulid Id { get; set; } = Ulid.NewUlid();
    public Ulid UserId { get; set; }
    public string FullName { get; set; } = null!;
    public DateOnly? BirthDate { get; set; }
    public string? Dni { get; set; }
    public string? Relationship { get; set; }
    public string? PersonalEmail { get; set; }
    public string? BankAccount { get; set; }
    public string? Alias { get; set; }

    public User User { get; set; } = null!;
}