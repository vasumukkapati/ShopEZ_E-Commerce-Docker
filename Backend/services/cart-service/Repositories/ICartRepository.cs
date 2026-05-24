using CartService.Models;

namespace CartService.Repositories
{
    public interface ICartRepository
    {
        Task<IEnumerable<CartItem>> GetByUserIdAsync(int userId);
        Task<CartItem> GetItemAsync(int userId, int productId);
        Task AddAsync(CartItem item);
        Task UpdateAsync(CartItem item);
        Task DeleteAsync(CartItem item);
        Task ClearAsync(int userId);
        Task SaveChangesAsync();
    }
}
