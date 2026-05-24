using Moq;
using Microsoft.Extensions.Configuration;
using ProductService.Data;
using ProductService.Models;
using ProductService.Repositories;
using Xunit;
using Microsoft.EntityFrameworkCore;

namespace ProductService.Tests.RepositoryTest
{
    public class ProductRepositoryTests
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
        public async Task AddAsync_AddsProductToDatabase()
        {
            // Arrange
            var context = GetDbContext();
            
            // Mock Configuration for Dapper connection string
            var mockConfig = new Mock<IConfiguration>();
            mockConfig.Setup(c => c.GetSection("ConnectionStrings")["DefaultConnection"]).Returns("FakeConnectionString");

            var repository = new ProductRepository(context, mockConfig.Object);
            var product = new Product { Name = "Test Product", Price = 99.99m };

            // Act
            var result = await repository.AddAsync(product);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Product", result.Name);
            Assert.Equal(1, await context.Products.CountAsync());
        }
    }
}
