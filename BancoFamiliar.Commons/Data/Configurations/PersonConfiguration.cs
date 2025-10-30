using BancoFamiliar.Commons.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancoFamiliar.Commons.Data.Configurations;

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable("person");
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
            .HasConversion(
                ulid => ulid.ToString(),
                str => Ulid.Parse(str))
            .HasMaxLength(26)
            .IsRequired();
        
        builder.Property(e => e.BirthDate)
            .HasColumnType("date");
        
        builder.Property(e => e.UserId)
            .HasConversion(
                ulid => ulid.ToString(),
                str => Ulid.Parse(str))
            .HasMaxLength(26)
            .IsRequired();
        
        builder.Property(e => e.FullName)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(e => e.Dni)
            .HasMaxLength(50);
        
        builder.Property(e => e.Relationship)
            .HasMaxLength(100);
        
        builder.Property(e => e.PersonalEmail)
            .HasMaxLength(320);
        
        builder.Property(e => e.BankAccount)
            .HasMaxLength(50);
        
        builder.Property(e => e.Alias)
            .HasMaxLength(50);

        builder.HasIndex(e => e.PersonalEmail)
            .HasDatabaseName("idx_person_email");

        builder.HasOne(e => e.User)
            .WithOne(u => u.Person)
            .HasForeignKey<Person>(e => e.UserId);
    }
}