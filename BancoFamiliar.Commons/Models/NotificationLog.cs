using BancoFamiliar.Commons.Enums;

namespace BancoFamiliar.Commons.Models;

public class NotificationLog
{
    public Ulid Id { get; set; } = Ulid.NewUlid();
    public Ulid UserId { get; set; }
    public string Type { get; set; } = null!;
    public string Body { get; set; } = null!;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public NotificationStatus Status { get; set; } = NotificationStatus.pending;

    public User User { get; set; } = null!;
}