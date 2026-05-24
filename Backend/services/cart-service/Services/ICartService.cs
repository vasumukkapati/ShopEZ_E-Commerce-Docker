using CartService.DTOs;
using CartService.Models;

namespace CartService.Services
{
    public interface ICartService
    {
        Task<IEnumerable<CartItem>> GetCartAsync(int userId);
        Task AddToCartAsync(int userId, CartItemDto dto);
        Task UpdateQuantityAsync(int userId, int productId, int quantity);
        Task RemoveFromCartAsync(int userId, int productId);
        Task ClearCartAsync(int userId);
    }
}
