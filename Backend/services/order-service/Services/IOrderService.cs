using OrderService.DTOs;
using OrderService.Models;

namespace OrderService.Services;

public interface IOrderService
{
    Task<Order> Create(OrderDto dto);
    Task<List<Order>> GetAll();
    Task<Order?> GetById(int id);
    Task<List<Order>> GetByUserId(int userId);
    Task<bool> Cancel(int orderId);
}
