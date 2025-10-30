using BancoFamiliar.Commons.Enums;
using BancoFamiliar.Commons.Request;
using BancoFamiliar.Commons.Response;

namespace BancoFamiliar.Commons.Interfaces.IServices;

public interface IOnboardingService
{
    Task<SignupResponse> SignupAsync(SignupRequest req, CancellationToken ct);
}
