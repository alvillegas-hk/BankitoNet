using BancoFamiliar.Commons.Data;
using BancoFamiliar.Commons.Interfaces.IRepository;
using BancoFamiliar.Commons.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoFamiliar.Core.Repository;

public class LoginRepository(AppDbContext db): ILoginRepository
{
    public Task<User> GetByUserNameAsync(string userName, CancellationToken ct)
    {
      
        return db.Users.Where(u => u.UserName == userName).FirstOrDefaultAsync(ct);
    }
}