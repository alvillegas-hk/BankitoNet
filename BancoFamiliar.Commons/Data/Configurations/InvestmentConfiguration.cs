using BancoFamiliar.Commons.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancoFamiliar.Commons.Data.Configurations;

public class InvestmentConfiguration : IEntityTypeConfiguration<Investment>
{
    public void Configure(EntityTypeBuilder<Investment> builder)
    {
        builder.ToTable("investment");
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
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
        
        builder.Property(e => e.Type)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(e => e.Amount)
            .HasColumnType("numeric(18,2)")
            .IsRequired();
        
        builder.Property(e => e.GainAmount)
            .HasColumnType("numeric(18,2)");
        
        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("timezone('utc', now())")
            .IsRequired();

        builder.HasIndex(e => e.FamilyId)
            .HasDatabaseName("idx_investment_family");

        builder.HasOne(e => e.Family)
            .WithMany(f => f.Investments)
            .HasForeignKey(e => e.FamilyId);
    }
}