using BancoFamiliar.Commons.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancoFamiliar.Commons.Data.Configurations;

public class LoanRequestConfiguration : IEntityTypeConfiguration<LoanRequest>
{
    public void Configure(EntityTypeBuilder<LoanRequest> builder)
    {
        builder.ToTable("loan_request");
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
            .HasConversion(
                ulid => ulid.ToString(),
                str => Ulid.Parse(str))
            .HasMaxLength(26)
            .IsRequired();
        
        builder.Property(e => e.UserId)
            .HasConversion(
                ulid => ulid.ToString(),
                str => Ulid.Parse(str))
            .HasMaxLength(26)
            .IsRequired();
        
        builder.Property(e => e.FamilyId)
            .HasConversion(
                ulid => ulid.ToString(),
                str => Ulid.Parse(str))
            .HasMaxLength(26)
            .IsRequired();
        
        builder.Property(e => e.Principal)
            .HasColumnType("numeric(18,2)")
            .IsRequired();
        
        builder.Property(e => e.NInstallments)
            .IsRequired()
            .HasColumnType("n_installments_enum");
        
        builder.Property(e => e.InterestRate)
            .HasColumnType("numeric(9,4)")
            .IsRequired();
        
        builder.Property(e => e.InterestAmount)
            .HasColumnType("numeric(18,2)")
            .IsRequired();
        
        builder.Property(e => e.TotalAmount)
            .HasColumnType("numeric(18,2)")
            .IsRequired();
        
        builder.Property(e => e.InstallmentAmount)
            .HasColumnType("numeric(18,2)")
            .IsRequired();
        
        builder.Property(e => e.Status)
            .IsRequired()
            .HasColumnType("loan_request_status_enum");
        
        builder.Property(e => e.RequestedAt)
            .IsRequired();

        builder.Property(e => e.PaymentMethod)
            .HasColumnType("payment_method_enum");

        builder.HasIndex(e => e.UserId)
            .HasDatabaseName("idx_loan_request_user");
        
        builder.HasIndex(e => e.FamilyId)
            .HasDatabaseName("idx_loan_request_family");
        
        builder.HasIndex(e => e.Status)
            .HasDatabaseName("idx_loan_request_status");

        builder.HasCheckConstraint("loan_amounts_consistency_chk", 
            "total_amount >= principal");

        builder.HasOne(e => e.User)
            .WithMany(u => u.LoanRequests)
            .HasForeignKey(e => e.UserId);

        builder.HasOne(e => e.Family)
            .WithMany()
            .HasForeignKey(e => e.FamilyId);

        builder.HasMany(e => e.Payments)
            .WithOne(p => p.Loan)
            .HasForeignKey(p => p.LoanId);
    }
}