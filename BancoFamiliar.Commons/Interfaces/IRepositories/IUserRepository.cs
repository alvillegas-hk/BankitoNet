using BancoFamiliar.Commons.Models;

namespace BancoFamiliar.Commons.Interfaces.IRepository;

public interface IUserRepository
{
    Task<bool> EmailExistsAsync(string email, CancellationToken ct);
    Task AddAsync(User user, CancellationToken ct);
}