using BancoFamiliar.Commons.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancoFamiliar.Commons.Data.Configurations;

public class ContributionConfiguration : IEntityTypeConfiguration<Contribution>
{
   public void Configure(EntityTypeBuilder<Contribution> builder)
    {
        builder.ToTable("contribution");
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
        
        builder.Property(e => e.Amount)
            .HasColumnType("numeric(18,2)")
            .IsRequired();
        
        builder.Property(e => e.Type)
            .IsRequired()
            .HasColumnType("contribution_type_enum");
        
        builder.Property(e => e.Period)
            .HasMaxLength(7);
        
        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("timezone('utc', now())")
            .IsRequired();

        builder.HasIndex(e => e.UserId)
            .HasDatabaseName("idx_contribution_user");
        
        builder.HasIndex(e => e.FamilyId)
            .HasDatabaseName("idx_contribution_family");
        
        builder.HasIndex(e => e.Period)
            .HasDatabaseName("idx_contribution_period");

        builder.HasIndex(e => new { e.UserId, e.Type, e.Period })
            .HasDatabaseName("uq_contribution_user_monthly_period")
            .IsUnique()
            .HasFilter("period IS NOT NULL AND type = 'monthly'");

        builder.HasCheckConstraint("contribution_period_chk",
            "period IS NULL OR period ~ '^[0-9]{4}-[0-1][0-9]$'");

        builder.HasOne(e => e.User)
            .WithMany(u => u.Contributions)
            .HasForeignKey(e => e.UserId);

        builder.HasOne(e => e.Family)
            .WithMany()
            .HasForeignKey(e => e.FamilyId);
    }
}