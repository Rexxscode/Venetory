using Microsoft.AspNetCore.Mvc;
using Venetory.API.DTOs;
using Venetory.API.Services;

namespace Venetory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var success = await _authService.LoginAsync(request.Email, request.Password, HttpContext);
        
        if (!success)
            return Unauthorized(new { message = "Invalid credentials" });

        return Ok(new { message = "Login successful" });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _authService.LogoutAsync(HttpContext);
        return Ok(new { message = "Logout successful" });
    }

    [HttpGet("check")]
    public IActionResult CheckAuth()
    {
        if (_authService.IsAuthenticated(HttpContext))
        {
            return Ok(new
            {
                isAuthenticated = true,
                email = _authService.GetCurrentEmail(HttpContext),
                role = _authService.GetCurrentUserRole(HttpContext)
            });
        }

        return Unauthorized(new { isAuthenticated = false });
    }
}