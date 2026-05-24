using CartService.Data;
using CartService.Models;
using CartService.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CartService.Tests.RepositoryTest
{
    public class CartRepositoryTests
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
        public async Task AddAsync_AddsItem()
        {
            // Arrange
            var context = GetDbContext();
            var repo = new CartRepository(context);
            var item = new CartItem { UserId = 1, ProductId = 1, Quantity = 2 };

            // Act
            await repo.AddAsync(item);
            await repo.SaveChangesAsync();

            // Assert
            Assert.Equal(1, await context.CartItems.CountAsync());
        }

        [Fact]
        public async Task GetItemAsync_ReturnsCorrectItem()
        {
            // Arrange
            var context = GetDbContext();
            context.CartItems.Add(new CartItem { UserId = 1, ProductId = 1, Quantity = 2 });
            context.CartItems.Add(new CartItem { UserId = 1, ProductId = 2, Quantity = 3 });
            await context.SaveChangesAsync();
            var repo = new CartRepository(context);

            // Act
            var item = await repo.GetItemAsync(1, 1);

            // Assert
            Assert.NotNull(item);
            Assert.Equal(2, item.Quantity);
        }
    }
}
