using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductService.Models;
using ProductService.Services;

namespace ProductService.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;
    private readonly IWebHostEnvironment _env;

    public ProductsController(IProductService service, IWebHostEnvironment env)
    {
        _service = service;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _service.GetAll();
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetById(id);
        if (product == null) return NotFound();
        return Ok(product);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string query)
    {
        var products = await _service.Search(query);
        return Ok(products);
    }

    [HttpGet("paged")]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var products = await _service.GetPaged(page, pageSize);
        return Ok(products);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {
        if (product.Price < 0) return BadRequest("Price cannot be negative");
        if (product.Stock < 0) return BadRequest("Stock cannot be negative");

        var existingProduct = await _service.GetAll();
        if (existingProduct.Any(p => p.Name == product.Name && Math.Abs(p.Price - product.Price) < 0.01m))
        {
            return Conflict(new { message = "Product already exists!" });
        }

        var result = await _service.Add(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Product product)
    {
        if (product.Price < 0) return BadRequest("Price cannot be negative");
        if (product.Stock < 0) return BadRequest("Stock cannot be negative");

        var result = await _service.Update(id, product);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var success = await _service.Delete(id);
            if (!success) return NotFound(new { message = "Product not found" });
            return Ok(new { message = "Your product is deleted successfully" });
        }
        catch (Exception ex)
        {
            // Usually happens if product is referenced in orders (Foreign Key constraint)
            return BadRequest(new { message = "Cannot delete product because it is linked to existing orders or other records." });
        }
    }

    [HttpPatch("{id}/decrement-stock")]
    public async Task<IActionResult> DecrementStock(int id, [FromBody] int quantity)
    {
        var result = await _service.DecrementStock(id, quantity);
        if (!result) return BadRequest("Unable to decrement stock. Product might not exist or insufficient stock.");
        return Ok();
    }

    [HttpPatch("{id}/increment-stock")]
    public async Task<IActionResult> IncrementStock(int id, [FromBody] int quantity)
    {
        var result = await _service.IncrementStock(id, quantity);
        if (!result) return BadRequest("Unable to increment stock. Product might not exist.");
        return Ok();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("upload")]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        if (file == null || file.Length == 0) return BadRequest("No file uploaded");

        var uploadsFolder = Path.Combine(_env.ContentRootPath, "wwwroot", "images");
        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var url = $"http://localhost:5000/api/products/images/{uniqueFileName}";
        return Ok(new { url });
    }
}
