namespace BancoFamiliar.Commons.Models;

public class YearlyDistribution
{
    public Ulid Id { get; set; } = Ulid.NewUlid();
    public Ulid FamilyId { get; set; }
    public int Year { get; set; }
    public decimal TotalInterest { get; set; }
    public DateTime DistributedAt { get; set; } = DateTime.UtcNow;

    public FamilyGroup Family { get; set; } = null!;
}