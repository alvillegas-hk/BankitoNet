using BancoFamiliar.Commons.Data;
using BancoFamiliar.Commons.Interfaces.IRepository;
using BancoFamiliar.Commons.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoFamiliar.Core.Repository;

public sealed class FamilyGroupRepository(AppDbContext db) : IFamilyGroupRepository
{
    private readonly AppDbContext _db = db;

    public Task<FamilyGroup?> GetByIdAsync(Ulid id, bool forUpdate, CancellationToken ct)
    {
        var q = _db.FamilyGroups.AsQueryable().Where(x => x.Id == id).AsTracking();
        // si quieres lock explícito:
        // return q.ForUpdate().FirstOrDefaultAsync(ct);  // (Npgsql 9+)
        return q.FirstOrDefaultAsync(ct);
    }

    public Task AddAsync(FamilyGroup fg, CancellationToken ct) => _db.FamilyGroups.AddAsync(fg, ct).AsTask();

    public Task<int> CountMembersAsync(Ulid familyId, CancellationToken ct)
        => _db.Users.Where(u => u.FamilyId == familyId).CountAsync(ct);
}