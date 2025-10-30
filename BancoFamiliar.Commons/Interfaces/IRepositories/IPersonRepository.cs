using BancoFamiliar.Commons.Models;

namespace BancoFamiliar.Commons.Interfaces.IRepository;

public interface IPersonRepository
{
    Task AddAsync(Person p, CancellationToken ct);

}