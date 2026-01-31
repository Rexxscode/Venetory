using Microsoft.AspNetCore.Mvc;
using Venetory.API.DTOs;
using Venetory.API.Services;

namespace Venetory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IAuthService _authService;

    public ProductsController(IProductService productService, IAuthService authService)
    {
        _productService = productService;
        _authService = authService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        if (!_authService.IsAuthenticated(HttpContext))
            return Unauthorized();

        var products = await _productService.GetAllProductsAsync();
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        if (!_authService.IsAuthenticated(HttpContext))
            return Unauthorized();

        var product = await _productService.GetProductByIdAsync(id);
        
        if (product == null)
            return NotFound(new { message = "Product not found" });

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] ProductDto productDto)
    {
        if (!_authService.IsAuthenticated(HttpContext))
            return Unauthorized();

        var createdProduct = await _productService.CreateProductAsync(productDto);
        return CreatedAtAction(nameof(GetProductById), new { id = createdProduct.Id }, createdProduct);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductDto productDto)
    {
        if (!_authService.IsAuthenticated(HttpContext))
            return Unauthorized();

        var updatedProduct = await _productService.UpdateProductAsync(id, productDto);
        
        if (updatedProduct == null)
            return NotFound(new { message = "Product not found" });

        return Ok(updatedProduct);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        if (!_authService.IsAuthenticated(HttpContext))
            return Unauthorized();

        var result = await _productService.DeleteProductAsync(id);
        
        if (!result)
            return NotFound(new { message = "Product not found" });

        return Ok(new { message = "Product deleted successfully" });
    }
}