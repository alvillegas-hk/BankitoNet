using AutoMapper;
using BancoFamiliar.Commons.Interfaces.IRepository;
using BancoFamiliar.Commons.Interfaces.IServices;
using BancoFamiliar.Commons.Request;
using BancoFamiliar.Commons.Response;

namespace BancoFamiliar.Core.Services;

public sealed class LoginService(IMapper mapper, ILoginRepository loginRepo ): ILoginService
{
    #region Login

    public async Task<LoginResponse> LoginAsync(LoginRequest req, CancellationToken ct)
    {
        var res = await loginRepo.GetByUserNameAsync(req.UserName, ct);
        
        var loginResponse = mapper.Map<LoginResponse>(res);
        
        return loginResponse;
    }
    

    #endregion
}