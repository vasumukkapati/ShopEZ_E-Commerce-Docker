using System.Text.Json;
using CartService.DTOs;
using CartService.Models;
using CartService.Repositories;

namespace CartService.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _repository;
        private readonly IHttpClientFactory _clientFactory;
        private const string ProductServiceUrl = "http://product-service/api/products";

        public CartService(ICartRepository repository, IHttpClientFactory clientFactory)
        {
            _repository = repository;
            _clientFactory = clientFactory;
        }

        public async Task<IEnumerable<CartItem>> GetCartAsync(int userId)
        {
            return await _repository.GetByUserIdAsync(userId);
        }

        private async Task CheckStock(int productId, int quantityRequested)
        {
            var client = _clientFactory.CreateClient();
            var response = await client.GetAsync($"{ProductServiceUrl}/{productId}");
            if (!response.IsSuccessStatusCode) throw new Exception("Product not found.");

            var productJson = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var product = JsonSerializer.Deserialize<JsonElement>(productJson, options);

            int stock = product.GetProperty("stock").GetInt32();
            if (stock < quantityRequested)
            {
                throw new Exception($"Insufficient stock. Available: {stock}");
            }
        }

        public async Task AddToCartAsync(int userId, CartItemDto dto)
        {
            var existing = await _repository.GetItemAsync(userId, dto.ProductId);
            int newTotalQuantity = (existing?.Quantity ?? 0) + dto.Quantity;

            await CheckStock(dto.ProductId, newTotalQuantity);

            if (existing != null)
            {
                existing.Quantity = newTotalQuantity;
                await _repository.UpdateAsync(existing);
            }
            else
            {
                var newItem = new CartItem
                {
                    UserId = userId,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                };
                await _repository.AddAsync(newItem);
            }

            await _repository.SaveChangesAsync();
        }

        public async Task UpdateQuantityAsync(int userId, int productId, int quantity)
        {
            if (quantity > 0)
            {
                await CheckStock(productId, quantity);
            }

            var item = await _repository.GetItemAsync(userId, productId);
            if (item == null) return;

            item.Quantity = quantity;
            if (item.Quantity <= 0)
            {
                await _repository.DeleteAsync(item);
            }
            else
            {
                await _repository.UpdateAsync(item);
            }

            await _repository.SaveChangesAsync();
        }

        public async Task RemoveFromCartAsync(int userId, int productId)
        {
            var item = await _repository.GetItemAsync(userId, productId);
            if (item != null)
            {
                await _repository.DeleteAsync(item);
                await _repository.SaveChangesAsync();
            }
        }

        public async Task ClearCartAsync(int userId)
        {
            await _repository.ClearAsync(userId);
            await _repository.SaveChangesAsync();
        }
    }
}
