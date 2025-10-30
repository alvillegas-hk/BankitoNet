using BancoFamiliar.Commons.Models;

namespace BancoFamiliar.Commons.Interfaces.IRepository;

public interface IFamilyGroupRepository
{
    Task<FamilyGroup?> GetByIdAsync(Ulid id, bool forUpdate, CancellationToken ct);
    Task AddAsync(FamilyGroup fg, CancellationToken ct);
    Task<int> CountMembersAsync(Ulid familyId, CancellationToken ct);
}