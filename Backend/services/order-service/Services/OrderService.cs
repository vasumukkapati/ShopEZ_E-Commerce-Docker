using System.Text.Json;
using OrderService.DTOs;
using OrderService.Models;
using OrderService.Repositories;

namespace OrderService.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repo;
    private readonly IHttpClientFactory _clientFactory;
    private const string ProductServiceUrl = "http://product-service/api/products";

    public OrderService(IOrderRepository repo, IHttpClientFactory clientFactory)
    {
        _repo = repo;
        _clientFactory = clientFactory;
    }

    public async Task<Order> Create(OrderDto dto)
    {
        if (dto.Items == null || !dto.Items.Any())
        {
            throw new ArgumentException("Order cannot be created with an empty cart.", nameof(dto.Items));
        }

        var order = new Order
        {
            UserId = dto.UserId,
            OrderDate = DateTime.Now,
            OrderItems = new List<OrderItem>()
        };

        decimal total = 0;
        var client = _clientFactory.CreateClient();

        foreach (var item in dto.Items)
        {
            // 1. Fetch Product details from ProductService
            var response = await client.GetAsync($"{ProductServiceUrl}/{item.ProductId}");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Product {item.ProductId} not found.");
            }

            var productJson = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var product = JsonSerializer.Deserialize<JsonElement>(productJson, options);

            // 2. Check stock
            int stock = product.GetProperty("stock").GetInt32();
            if (stock < item.Quantity)
            {
                throw new Exception($"Insufficient stock for product {product.GetProperty("name").GetString()}. Available: {stock}");
            }

            // 3. Get Price
            decimal price = product.GetProperty("price").GetDecimal();
            decimal itemTotal = price * item.Quantity;
            total += itemTotal;

            order.OrderItems.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = price
            });

            // 4. Decrement Stock
            var patchResponse = await client.PatchAsync(
                $"{ProductServiceUrl}/{item.ProductId}/decrement-stock",
                new StringContent(JsonSerializer.Serialize(item.Quantity), System.Text.Encoding.UTF8, "application/json")
            );

            if (!patchResponse.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to decrement stock for product {item.ProductId}.");
            }
        }

        order.TotalAmount = total;
        return await _repo.CreateAsync(order);
    }

    public async Task<List<Order>> GetAll() => await _repo.GetAllAsync();

    public async Task<Order?> GetById(int id) => await _repo.GetByIdAsync(id);
    public async Task<List<Order>> GetByUserId(int userId) => await _repo.GetByUserIdAsync(userId);

    public async Task<bool> Cancel(int orderId)
    {
        var order = await _repo.GetByIdAsync(orderId);
        if (order == null) return false;

        var client = _clientFactory.CreateClient();

        foreach (var item in order.OrderItems)
        {
            // Increment Stock back in ProductService
            var patchResponse = await client.PatchAsync(
                $"{ProductServiceUrl}/{item.ProductId}/increment-stock",
                new StringContent(JsonSerializer.Serialize(item.Quantity), System.Text.Encoding.UTF8, "application/json")
            );

            if (!patchResponse.IsSuccessStatusCode)
            {
                // Log error but continue with other items? 
                // For now, just continue.
            }
        }

        return await _repo.DeleteAsync(orderId);
    }
}
