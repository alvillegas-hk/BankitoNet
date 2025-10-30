using BancoFamiliar.Commons.Enums;

namespace BancoFamiliar.Commons.Models;
public class Contribution
{
    public Ulid Id { get; set; } = Ulid.NewUlid();
    public Ulid UserId { get; set; }
    public Ulid FamilyId { get; set; } 
    public decimal Amount { get; set; }
    public ContributionType Type { get; set; }
    public string? Period { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public FamilyGroup Family { get; set; } = null!;
}