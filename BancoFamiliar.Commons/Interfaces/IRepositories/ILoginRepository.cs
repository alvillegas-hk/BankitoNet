using BancoFamiliar.Commons.Models;

namespace BancoFamiliar.Commons.Interfaces.IRepository;

public interface ILoginRepository
{
    Task<User> GetByUserNameAsync (string userName, CancellationToken ct);
}