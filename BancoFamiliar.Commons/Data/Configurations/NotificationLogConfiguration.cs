using BancoFamiliar.Commons.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancoFamiliar.Commons.Data.Configurations;

public class NotificationLogConfiguration : IEntityTypeConfiguration<NotificationLog>
{
    public void Configure(EntityTypeBuilder<NotificationLog> builder)
    {
        builder.ToTable("notification_log");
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
        
        builder.Property(e => e.Type)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(e => e.Body)
            .IsRequired();
        
        builder.Property(e => e.Status)
            .IsRequired()
            .HasColumnType("notification_status_enum");
        
        builder.Property(e => e.SentAt)
            .IsRequired();

        builder.HasIndex(e => e.UserId)
            .HasDatabaseName("idx_notification_user");
        
        builder.HasIndex(e => e.Status)
            .HasDatabaseName("idx_notification_status");

        builder.HasOne(e => e.User)
            .WithMany(u => u.Notifications)
            .HasForeignKey(e => e.UserId);
    }
}