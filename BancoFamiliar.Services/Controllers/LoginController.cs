using BancoFamiliar.Commons.Interfaces.IServices;
using BancoFamiliar.Commons.Request;
using Microsoft.AspNetCore.Mvc;

namespace BancoFamiliar.Services.Controllers;

[ApiController]
[Route("[controller]")]
public class LoginController : ControllerBase
{
    private readonly ILoginService _svc;
    public LoginController(ILoginService svc) => _svc = svc;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req, CancellationToken ct)
    {
        var res = await _svc.LoginAsync(req, ct);
        return Ok(res);
    }
}

