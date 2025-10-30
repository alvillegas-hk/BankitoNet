using BancoFamiliar.Commons.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancoFamiliar.Commons.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("user");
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
        
        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(320);
        
        builder.Property(e => e.UserName)
            .IsRequired()
            .HasMaxLength(320);
        
        builder.Property(e => e.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);
        
        builder.Property(e => e.RefreshToken)
            .HasMaxLength(500); // Tamaño suficiente para un token seguro
        
        builder.Property(e => e.RefreshTokenExpiresAt);
        
        builder.Property(e => e.Role)
            .IsRequired()
            .HasColumnType("role_enum");
        
        builder.Property(e => e.Priority)
            .IsRequired();
        
        builder.Property(e => e.JoinedAt)
            .IsRequired();

        builder.Property(e => e.LastLoginAt);

        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // Índices
        builder.HasIndex(e => e.FamilyId)
            .HasDatabaseName("idx_user_family_id");
        
        builder.HasIndex(e => e.Role)
            .HasDatabaseName("idx_user_role");

        builder.HasIndex(e => e.Email)
            .IsUnique()
            .HasDatabaseName("uq_user_email");

        builder.HasIndex(e => e.RefreshToken)
            .HasDatabaseName("idx_user_refresh_token")
            .HasFilter("refresh_token IS NOT NULL"); // Índice parcial solo para tokens activos

        builder.HasIndex(e => e.IsActive)
            .HasDatabaseName("idx_user_is_active");

        // Check constraint
        builder.HasCheckConstraint("ck_user_priority_nonneg", "priority >= 0");

        // Relaciones
        builder.HasOne(e => e.Family)
            .WithMany(f => f.Users)
            .HasForeignKey(e => e.FamilyId);

        builder.HasOne(e => e.Person)
            .WithOne(p => p.User)
            .HasForeignKey<Person>(p => p.UserId);
    }
}