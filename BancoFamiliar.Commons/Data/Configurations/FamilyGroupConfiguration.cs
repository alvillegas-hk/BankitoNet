using BancoFamiliar.Commons.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancoFamiliar.Commons.Data.Configurations;

public class FamilyGroupConfiguration : IEntityTypeConfiguration<FamilyGroup>
{
    public void Configure(EntityTypeBuilder<FamilyGroup> builder)
    {
        builder.ToTable("family_group");
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
            .HasConversion(
                ulid => ulid.ToString(),
                str => Ulid.Parse(str))
            .HasMaxLength(26)
            .IsRequired();
        
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(e => e.InitialAmount)
            .HasColumnType("numeric(18,2)")
            .IsRequired();
        
        builder.Property(e => e.MonthlyContribution)
            .HasColumnType("numeric(18,2)")
            .IsRequired();
        
        builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("timezone('utc', now())")
            .IsRequired();

        builder.HasCheckConstraint("ck_family_group_max_members", "max_members > 0");

        builder.HasMany(e => e.Users)
            .WithOne(u => u.Family)
            .HasForeignKey(u => u.FamilyId);
    }
}