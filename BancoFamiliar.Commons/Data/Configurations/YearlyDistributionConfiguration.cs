using BancoFamiliar.Commons.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancoFamiliar.Commons.Data.Configurations;

public class YearlyDistributionConfiguration : IEntityTypeConfiguration<YearlyDistribution>
{
    public void Configure(EntityTypeBuilder<YearlyDistribution> builder)
    {
        builder.ToTable("yearly_distribution");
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
        
        builder.Property(e => e.TotalInterest)
            .HasColumnType("numeric(18,2)")
            .IsRequired();
        
        builder.Property(e => e.DistributedAt)
            .IsRequired();

        builder.HasIndex(e => new { e.FamilyId, e.Year })
            .IsUnique()
            .HasDatabaseName("uq_yearly_distribution_family_year");

        builder.HasCheckConstraint("ck_yearly_distribution_year_range", 
            "year BETWEEN 2000 AND 9999");

        builder.HasOne(e => e.Family)
            .WithMany(f => f.YearlyDistributions)
            .HasForeignKey(e => e.FamilyId);
    }
}