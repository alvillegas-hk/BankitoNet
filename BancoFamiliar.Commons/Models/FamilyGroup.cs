namespace BancoFamiliar.Commons.Models;



public class FamilyGroup
{
    public Ulid Id { get; set; } = Ulid.NewUlid();
    public string Name { get; set; } = null!;
    
    public int MaxMembers { get; set; }
    public decimal InitialAmount { get; set; }
    public decimal MonthlyContribution { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<User> Users { get; set; } = [];
    public ICollection<Investment> Investments { get; set; } = [];
    public ICollection<YearlyDistribution> YearlyDistributions { get; set; } = [];
}