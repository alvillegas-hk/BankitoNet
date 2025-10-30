using BancoFamiliar.Commons.Data;
using BancoFamiliar.Commons.Interfaces.IRepository;
using Microsoft.EntityFrameworkCore.Storage;

namespace BancoFamiliar.Core.Repository;

public sealed class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    private readonly AppDbContext _db = db;

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct)
        => _db.Database.BeginTransactionAsync(ct);

    public Task<int> SaveChangesAsync(CancellationToken ct)
        => _db.SaveChangesAsync(ct);

    public Task CommitAsync(CancellationToken ct)
        => _db.Database.CurrentTransaction!.CommitAsync(ct);

    public Task RollbackAsync(CancellationToken ct)
        => _db.Database.CurrentTransaction!.RollbackAsync(ct);
}