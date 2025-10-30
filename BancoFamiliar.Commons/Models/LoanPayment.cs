using BancoFamiliar.Commons.Enums;

namespace BancoFamiliar.Commons.Models;

public class LoanPayment
{
    public Ulid Id { get; set; } = Ulid.NewUlid();
    public Ulid LoanId { get; set; }
    public string Period { get; set; } = null!;
    public DateTime DueDate { get; set; }
    public decimal AmountDue { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTime? PaidAt { get; set; }
    public LoanPaymentStatus Status { get; set; } = LoanPaymentStatus.pending;

    public LoanRequest Loan { get; set; } = null!;
}