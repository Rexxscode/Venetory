using Microsoft.AspNetCore.Http;

namespace Venetory.API.Services;

public interface IAuthService
{
    Task<bool> LoginAsync(string email, string password, HttpContext context);
    Task LogoutAsync(HttpContext context);
    bool IsAuthenticated(HttpContext context);
    string? GetCurrentUserId(HttpContext context);
    string? GetCurrentEmail(HttpContext context);
    string? GetCurrentUserRole(HttpContext context);
}