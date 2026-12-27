using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradeVibe.API.Dtos.Products;
using TradeVibe.API.Models;
using TradeVibe.API.Services.Interfaces;

namespace TradeVibe.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }
        return Ok(product);
    }

    /// <summary>Public endpoint — no auth required.</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll() => Ok(_productService.GetActiveAsync());

    /// <summary>Admin-only — create product.</summary>c
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create([FromBody] CreateProductDto product)
    {
        try
        {
            bool success = await _productService.CreateAsync(product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }

        return Created();
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto product)
    {
        Product? updatedProduct = await _productService.UpdateAsync(id, product);

        if (product == null)
            return NotFound(new { message = "Product not found." });

        return NoContent();
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        bool success = await _productService.DeleteAsync(id);

        if (!success)
            return NotFound(new { message = "Product not found." });

        return Ok();
    }

    [HttpGet("search-combo-box-dtos")]
    public IActionResult GetSearchComboBoxDtos()
    {
        var dtos = _productService.GetSearchComboBoxDtos();
        return Ok(dtos);
    }

    [HttpGet("order-by-combo-box-dtos")]
    public IActionResult GetOrderByComboBoxDtos()
    {
        var dtos = _productService.GetOrderByComboBoxDtos();
        return Ok(dtos);
    }

}
