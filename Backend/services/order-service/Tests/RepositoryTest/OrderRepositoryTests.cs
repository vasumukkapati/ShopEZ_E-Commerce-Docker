using Moq;
using OrderService.Data;
using OrderService.Models;
using OrderService.Repositories;
using Xunit;
using Microsoft.EntityFrameworkCore;

namespace OrderService.Tests.RepositoryTest
{
    public class OrderRepositoryTests
    {
        private ApplicationDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();
            return context;
        }

        [Fact]
        public async Task CreateAsync_AddsOrderToDatabase()
        {
            // Arrange
            var context = GetDbContext();
            var repository = new OrderRepository(context);
            var order = new Order { UserId = 1, TotalAmount = 100m, OrderDate = DateTime.Now };

            // Act
            var result = await repository.CreateAsync(order);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(100m, result.TotalAmount);
            Assert.Equal(1, await context.Orders.CountAsync());
        }
    }
}
