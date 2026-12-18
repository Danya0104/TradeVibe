using TradeVibe.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TradeVibe.API.Models;
using TradeVibe.Data;

namespace TradeVibe.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) => _db = db;

    /// <summary>Public endpoint — no auth required.</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
        => Ok(await _db.Products.Where(p => p.IsActive == true).Take(50).ToListAsync());

    /// <summary>Admin-only — create product.</summary>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create([FromBody] Product product)
    {

        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = product.ProductId }, product);
    }

    /// <summary>Any authenticated user.</summary>
    [HttpPost("review")]
    [Authorize]
    public IActionResult AddReview() => Ok(new { message = "Review added" });
}
