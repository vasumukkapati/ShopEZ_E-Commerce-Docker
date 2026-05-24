using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.DTOs;
using OrderService.Services;

namespace OrderService.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(OrderDto dto)
    {
        try
        {
            var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                         ?? User.FindFirst("id")?.Value
                         ?? User.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized("User ID not found in token.");
            dto.UserId = int.Parse(userIdStr);

            var result = await _service.Create(dto);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyOrders()
    {
        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                     ?? User.FindFirst("id")?.Value
                     ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdStr)) return Unauthorized("User ID not found in token.");
        var userId = int.Parse(userIdStr);

        var orders = await _service.GetByUserId(userId);
        return Ok(orders);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _service.GetAll();
        return Ok(orders);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _service.GetById(id);
        if (order == null) return NotFound();
        return Ok(order);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var success = await _service.Cancel(id);
        if (!success) return NotFound(new { message = "Order not found" });
        return Ok(new { message = "Order cancelled successfully" });
    }
}
