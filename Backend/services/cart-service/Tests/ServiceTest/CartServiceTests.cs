using Moq;
using CartService.DTOs;
using CartService.Models;
using CartService.Repositories;
using CartService.Services;
using Xunit;

namespace CartService.Tests.ServiceTest
{
    public class CartServiceTests
    {
        private readonly Mock<ICartRepository> _mockRepo;
        private readonly Services.CartService _service;

        public CartServiceTests()
        {
            _mockRepo = new Mock<ICartRepository>();
            _service = new Services.CartService(_mockRepo.Object);
        }

        [Fact]
        public async Task AddToCartAsync_AddsNewItem_WhenNotExists()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetItemAsync(1, 1)).ReturnsAsync((CartItem)null);
            var dto = new CartItemDto { ProductId = 1, Quantity = 2 };

            // Act
            await _service.AddToCartAsync(1, dto);

            // Assert
            _mockRepo.Verify(r => r.AddAsync(It.Is<CartItem>(i => i.UserId == 1 && i.ProductId == 1 && i.Quantity == 2)), Times.Once);
            _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task AddToCartAsync_UpdatesQuantity_WhenExists()
        {
            // Arrange
            var existing = new CartItem { UserId = 1, ProductId = 1, Quantity = 2 };
            _mockRepo.Setup(r => r.GetItemAsync(1, 1)).ReturnsAsync(existing);
            var dto = new CartItemDto { ProductId = 1, Quantity = 3 };

            // Act
            await _service.AddToCartAsync(1, dto);

            // Assert
            Assert.Equal(5, existing.Quantity);
            _mockRepo.Verify(r => r.UpdateAsync(existing), Times.Once);
            _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateQuantityAsync_RemovesItem_WhenQuantityIsZero()
        {
            // Arrange
            var existing = new CartItem { UserId = 1, ProductId = 1, Quantity = 2 };
            _mockRepo.Setup(r => r.GetItemAsync(1, 1)).ReturnsAsync(existing);

            // Act
            await _service.UpdateQuantityAsync(1, 1, 0);

            // Assert
            _mockRepo.Verify(r => r.DeleteAsync(existing), Times.Once);
            _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
    }
}
