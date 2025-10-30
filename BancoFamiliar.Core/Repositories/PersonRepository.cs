using BancoFamiliar.Commons.Data;
using BancoFamiliar.Commons.Interfaces.IRepository;
using BancoFamiliar.Commons.Models;

namespace BancoFamiliar.Core.Repository;

public sealed class PersonRepository(AppDbContext db) : IPersonRepository
{
    private readonly AppDbContext _db = db;

    public Task AddAsync(Person p, CancellationToken ct)
        => _db.People.AddAsync(p, ct).AsTask();
}