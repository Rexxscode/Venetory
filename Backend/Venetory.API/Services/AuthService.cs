using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Venetory.API.Data;
using Venetory.API.Models;

namespace Venetory.API.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;

    public AuthService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> LoginAsync(string email, string password, HttpContext context)
    {
        // Validasi input
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return false;

        // Cari user berdasarkan email
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        
        // Verifikasi password
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return false;

        // Simpan ke session
        context.Session.SetString("UserId", user.Id.ToString());
        context.Session.SetString("UserEmail", user.Email);
        context.Session.SetString("UserRole", user.Role);
        
        return true;
    }

    public async Task LogoutAsync(HttpContext context)
    {
        context.Session.Clear();
        await Task.CompletedTask;
    }

    public bool IsAuthenticated(HttpContext context)
    {
        return !string.IsNullOrEmpty(context.Session.GetString("UserId"));
    }

    public string? GetCurrentUserId(HttpContext context)
    {
        return context.Session.GetString("UserId");
    }

    public string? GetCurrentEmail(HttpContext context)
    {
        return context.Session.GetString("UserEmail");
    }

    public string? GetCurrentUserRole(HttpContext context)
    {
        return context.Session.GetString("UserRole");
    }
}