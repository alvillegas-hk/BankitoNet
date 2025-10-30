using BancoFamiliar.Commons.Enums;

namespace BancoFamiliar.Commons.Models;

public class User
{
    public Ulid Id { get; set; } = Ulid.NewUlid();
    public Ulid FamilyId { get; set; }
    public string Email { get; set; } = null!;
    
    public string UserName { get; set; }
    public string PasswordHash { get; set; } = null!;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiresAt { get; set; }
    public Role Role { get; set; } = Role.user;
    public int Priority { get; set; } = 10;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public bool IsActive { get; set; } = true;

    public FamilyGroup Family { get; set; } = null!;
    public Person? Person { get; set; }
    public ICollection<Contribution> Contributions { get; set; } = [];
    public ICollection<LoanRequest> LoanRequests { get; set; } = [];
    public ICollection<NotificationLog> Notifications { get; set; } = [];
}