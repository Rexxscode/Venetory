using Microsoft.AspNetCore.Mvc;
using Venetory.API.Services;

namespace Venetory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IAuthService _authService;

    public DashboardController(IProductService productService, IAuthService authService)
    {
        _productService = productService;
        _authService = authService;
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetDashboardStats()
    {
        // Cek session
        if (!_authService.IsAuthenticated(HttpContext))
            return Unauthorized(new { message = "Unauthorized" });

        var totalProducts = await _productService.GetTotalProductsAsync();
        var totalStock = await _productService.GetTotalStockAsync();

        return Ok(new
        {
            totalProducts,
            totalStock
        });
    }
}