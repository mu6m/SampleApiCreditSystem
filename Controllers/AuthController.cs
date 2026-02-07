using Microsoft.AspNetCore.Mvc;
using ApiNet.DTOs;
using ApiNet.Services;

namespace ApiNet.Controllers;

[ApiController, Route("api/auth")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest req)
    {
        try { return Ok(await auth.RegisterAsync(req)); }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest req)
    {
        try { return Ok(await auth.LoginAsync(req)); }
        catch (UnauthorizedAccessException) { return Unauthorized(new { error = "Invalid credentials" }); }
    }
}
