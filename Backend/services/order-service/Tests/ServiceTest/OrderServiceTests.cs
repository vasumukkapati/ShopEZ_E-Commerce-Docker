using Moq;
using OrderService.DTOs;
using OrderService.Models;
using OrderService.Repositories;
using OrderService.Services;
using Xunit;

namespace OrderService.Tests.ServiceTest
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository> _mockRepo;
        private readonly Services.OrderService _service;

        public OrderServiceTests()
        {
            _mockRepo = new Mock<IOrderRepository>();
            _service = new Services.OrderService(_mockRepo.Object);
        }

        [Fact]
        public async Task CreateOrder_ReturnsOrder_WithCorrectTotal()
        {
            // Arrange
            var dto = new OrderDto
            {
                UserId = 1,
                Items = new List<OrderItemDto>
                {
                    new OrderItemDto { ProductId = 1, Quantity = 2, Price = 500 },
                    new OrderItemDto { ProductId = 2, Quantity = 1, Price = 200 }
                }
            };

            _mockRepo.Setup(repo => repo.CreateAsync(It.IsAny<Order>()))
                     .ReturnsAsync((Order o) => o);

            // Act
            var result = await _service.Create(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1200, result.TotalAmount); // (2 * 500) + (1 * 200)
            Assert.Equal(2, result.OrderItems.Count);
        }

        [Fact]
        public async Task CreateOrder_Fails_WhenCartIsEmpty()
        {
            // Arrange
            var dto = new OrderDto
            {
                UserId = 1,
                Items = new List<OrderItemDto>() // Empty cart
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.Create(dto));
        }
    }
}
