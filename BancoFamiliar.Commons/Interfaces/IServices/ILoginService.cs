using BancoFamiliar.Commons.Request;
using BancoFamiliar.Commons.Response;

namespace BancoFamiliar.Commons.Interfaces.IServices;

public interface ILoginService
{
    Task<LoginResponse> LoginAsync(LoginRequest req, CancellationToken ct);
}