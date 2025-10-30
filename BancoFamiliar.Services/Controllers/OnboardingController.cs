using BancoFamiliar.Commons.Interfaces.IServices;
using BancoFamiliar.Commons.Request;
using Microsoft.AspNetCore.Mvc;

namespace BancoFamiliar.Services.Controllers;

[ApiController]
[Route("[controller]")]
public class OnboardingController : ControllerBase
{
    private readonly IOnboardingService _svc;
    public OnboardingController(IOnboardingService svc) => _svc = svc;

    [HttpPost("signup")]
    public async Task<IActionResult> Signup([FromBody] SignupRequest req, CancellationToken ct)
    {
        var res = await _svc.SignupAsync(req, ct);
        return Created($"/api/users/{res.UserId}", res);
    }
}