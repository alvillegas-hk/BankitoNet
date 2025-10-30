using BancoFamiliar.Commons.Data;
using BancoFamiliar.Commons.Interfaces.IRepository;
using BancoFamiliar.Commons.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoFamiliar.Core.Repository;

public sealed class UserRepository(AppDbContext db) : IUserRepository
{
    private readonly AppDbContext _db = db;

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct)
        => _db.Users.AnyAsync(u => u.Email == email, ct);

    public Task AddAsync(User user, CancellationToken ct)
        => _db.Users.AddAsync(user, ct).AsTask();
}