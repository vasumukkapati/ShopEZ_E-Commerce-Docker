using Moq;
using ProductService.Models;
using ProductService.Repositories;
using ProductService.Services;
using Xunit;

namespace ProductService.Tests.ServiceTest
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _mockRepo;
        private readonly Services.ProductService _service;

        public ProductServiceTests()
        {
            _mockRepo = new Mock<IProductRepository>();
            _service = new Services.ProductService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsProducts_WhenTheyExist()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Price = 1000 },
                new Product { Id = 2, Name = "Mouse", Price = 50 }
            };
            _mockRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(products);

            // Act
            var result = await _service.GetAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetById_ReturnsProduct_WhenItExists()
        {
            // Arrange
            var product = new Product { Id = 1, Name = "Laptop", Price = 1000 };
            _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(product);

            // Act
            var result = await _service.GetById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Laptop", result?.Name);
        }

        [Fact]
        public async Task Add_ReturnsAddedProduct()
        {
            // Arrange
            var product = new Product { Name = "Keyboard", Price = 30 };
            _mockRepo.Setup(repo => repo.AddAsync(It.IsAny<Product>())).ReturnsAsync(product);

            // Act
            var result = await _service.Add(product);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Keyboard", result.Name);
        }

        [Fact]
        public async Task Search_ReturnsFilteredProducts_BasedOnQuery()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Gaming Laptop", Description = "High end gaming" },
                new Product { Id = 2, Name = "Office Laptop", Description = "Basic office work" }
            };
            
            _mockRepo.Setup(repo => repo.SearchAsync("Laptop")).ReturnsAsync(products);

            // Act
            var result = await _service.Search("Laptop");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.All(result, p => Assert.Contains("Laptop", p.Name));
        }
    }
}
