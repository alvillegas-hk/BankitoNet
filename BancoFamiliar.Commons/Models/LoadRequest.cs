using BancoFamiliar.Commons.Enums;

namespace BancoFamiliar.Commons.Models;

public class LoanRequest
{
    public Ulid Id { get; set; } = Ulid.NewUlid();
    public Ulid UserId { get; set; }
    public Ulid FamilyId { get; set; }
    public decimal Principal { get; set; }
    public NInstallments NInstallments { get; set; }
    public decimal InterestRate { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal InstallmentAmount { get; set; }
    public LoanRequestStatus Status { get; set; } = LoanRequestStatus.pending;
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ApprovedAt { get; set; }
    public int? PriorityReduction { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }

    public User User { get; set; } = null!;
    public FamilyGroup Family { get; set; } = null!;
    public ICollection<LoanPayment> Payments { get; set; } = [];
}