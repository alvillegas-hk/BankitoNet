using BancoFamiliar.Commons.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancoFamiliar.Commons.Data.Configurations;

public class LoanPaymentConfiguration : IEntityTypeConfiguration<LoanPayment>
{
    public void Configure(EntityTypeBuilder<LoanPayment> builder)
    {
        builder.ToTable("loan_payment");
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
            .HasConversion(
                ulid => ulid.ToString(),
                str => Ulid.Parse(str))
            .HasMaxLength(26)
            .IsRequired();
        
        builder.Property(e => e.LoanId)
            .HasConversion(
                ulid => ulid.ToString(),
                str => Ulid.Parse(str))
            .HasMaxLength(26)
            .IsRequired();
        
        builder.Property(e => e.Period)
            .IsRequired()
            .HasMaxLength(7);
        
        builder.Property(e => e.AmountDue)
            .HasColumnType("numeric(18,2)")
            .IsRequired();
        
        builder.Property(e => e.AmountPaid)
            .HasColumnType("numeric(18,2)")
            .IsRequired();
        
        builder.Property(e => e.Status)
            .IsRequired()
            .HasColumnType("loan_payment_status_enum");

        builder.HasIndex(e => new { e.LoanId, e.Period })
            .IsUnique()
            .HasDatabaseName("uq_loan_payment_loan_period");

        builder.HasCheckConstraint("loan_payment_period_chk",
            "period ~ '^[0-9]{4}-[0-1][0-9]$'");

        builder.HasOne(e => e.Loan)
            .WithMany(l => l.Payments)
            .HasForeignKey(e => e.LoanId);
    }
}