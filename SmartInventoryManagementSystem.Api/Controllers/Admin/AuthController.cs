using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartInventoryManagementSystem.Api.Auth;
using SmartInventoryManagementSystem.Domain.Features.Auth;
using SmartInventoryManagementSystem.Model.Admin;

namespace SmartInventoryManagementSystem.Api.Controllers.Admin;

[Route("api/admin/auth")]
public sealed class AuthController(AuthService auth, AdminTokenService tokens) : AdminControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterBusinessRequest req)
    {
        var res = await auth.RegisterBusinessAsync(req);
        if (!res.Success || res.Data is null) return FromResult(res);

        return StatusCode(201, new AuthResponse
        {
            Token = tokens.Issue(res.Data),
            UserId = res.Data.UserId,
            BusinessId = res.Data.BusinessId,
            BusinessName = res.Data.BusinessName,
            Currency = res.Data.Currency,
            FullName = res.Data.FullName,
            Email = res.Data.Email
        });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var res = await auth.LoginAdminAsync(req);
        if (!res.Success || res.Data is null) return FromResult(res);

        return Ok(new AuthResponse
        {
            Token = tokens.Issue(res.Data),
            UserId = res.Data.UserId,
            BusinessId = res.Data.BusinessId,
            BusinessName = res.Data.BusinessName,
            Currency = res.Data.Currency,
            FullName = res.Data.FullName,
            Email = res.Data.Email
        });
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var res = await auth.GetCurrentAdminAsync(UserId, BusinessId);
        return FromResult(res);
    }
}
