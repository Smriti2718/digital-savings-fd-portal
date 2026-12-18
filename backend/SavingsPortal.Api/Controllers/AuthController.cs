using Microsoft.AspNetCore.Mvc;
using SavingsPortal.Api.Services;

namespace SavingsPortal.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var response = await auth.LoginAsync(request);
        if (response is null)
            return Unauthorized(new { error = "Invalid email or password." });

        return response;
    }
}