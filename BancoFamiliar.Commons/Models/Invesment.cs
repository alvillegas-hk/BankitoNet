namespace BancoFamiliar.Commons.Models;

public class Investment
{
    public Ulid Id { get; set; } = Ulid.NewUlid();
    public Ulid FamilyId { get; set; }
    public string Type { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? GainAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public FamilyGroup Family { get; set; } = null!;
}