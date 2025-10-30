using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata; // <-- este using es clave
using BancoFamiliar.Commons.Enums;
using BancoFamiliar.Commons.Models;

namespace BancoFamiliar.Commons.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<FamilyGroup> FamilyGroups => Set<FamilyGroup>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<Contribution> Contributions => Set<Contribution>();
    public DbSet<LoanRequest> LoanRequests => Set<LoanRequest>();
    public DbSet<LoanPayment> LoanPayments => Set<LoanPayment>();
    public DbSet<Investment> Investments => Set<Investment>();
    public DbSet<YearlyDistribution> YearlyDistributions => Set<YearlyDistribution>();
    public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Enums nativos de Postgres
        modelBuilder.HasPostgresEnum<Role>("role_enum");
        modelBuilder.HasPostgresEnum<ContributionType>("contribution_type_enum");
        modelBuilder.HasPostgresEnum<NInstallments>("n_installments_enum");
        modelBuilder.HasPostgresEnum<LoanRequestStatus>("loan_request_status_enum");
        modelBuilder.HasPostgresEnum<PaymentMethod>("payment_method_enum");
        modelBuilder.HasPostgresEnum<LoanPaymentStatus>("loan_payment_status_enum");
        modelBuilder.HasPostgresEnum<NotificationStatus>("notification_status_enum");

        // Configs por clase
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // --- Forzar snake_case global (tablas/columnas/índices/FKs) ---
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(ToSnakeCase(entity.GetTableName()!));

            foreach (var prop in entity.GetProperties())
                prop.SetColumnName(ToSnakeCase(prop.GetColumnBaseName()));

            foreach (var key in entity.GetKeys())
                key.SetName(ToSnakeCase(key.GetName()));

            foreach (var fk in entity.GetForeignKeys())
                fk.SetConstraintName(ToSnakeCase(fk.GetConstraintName()!));

            foreach (var ix in entity.GetIndexes())
                ix.SetDatabaseName(ToSnakeCase(ix.GetDatabaseName()!));
        }
        // --- fin snake_case ---
    }

    private static string ToSnakeCase(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        var sb = new System.Text.StringBuilder(s.Length + 10);
        for (int i = 0; i < s.Length; i++)
        {
            var c = s[i];
            if (char.IsUpper(c))
            {
                if (i > 0 && (char.IsLower(s[i - 1]) || (i + 1 < s.Length && char.IsLower(s[i + 1]))))
                    sb.Append('_');
                sb.Append(char.ToLowerInvariant(c));
            }
            else sb.Append(c);
        }
        return sb.ToString();
    }
}
