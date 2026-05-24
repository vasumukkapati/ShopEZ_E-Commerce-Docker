using Moq;
using CartService.Controllers;
using CartService.DTOs;
using CartService.Models;
using CartService.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Xunit;

namespace CartService.Tests.ControllerTest
{
    public class CartControllerTests
    {
        private readonly Mock<ICartService> _mockService;
        private readonly CartController _controller;

        public CartControllerTests()
        {
            _mockService = new Mock<ICartService>();
            _controller = new CartController(_mockService.Object);
        }

        private void SetupUser(string userId)
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId)
            }, "mock"));
            _controller.ControllerContext = new ControllerContext()
            {
                HttpContext = new DefaultHttpContext() { User = user }
            };
        }

        [Fact]
        public async Task GetCart_ReturnsOkResult_WithCartItems()
        {
            // Arrange
            SetupUser("1");
            var items = new List<CartItem> { new CartItem { UserId = 1, ProductId = 1, Quantity = 2 } };
            _mockService.Setup(s => s.GetCartAsync(1)).ReturnsAsync(items);

            // Act
            var result = await _controller.GetCart();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<CartItem>>(okResult.Value);
            Assert.Single(returnValue);
        }

        [Fact]
        public async Task AddToCart_ReturnsOkResult()
        {
            // Arrange
            SetupUser("1");
            var dto = new CartItemDto { ProductId = 1, Quantity = 2 };

            // Act
            var result = await _controller.AddToCart(dto);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.AddToCartAsync(1, dto), Times.Once);
        }

        [Fact]
        public async Task UpdateQuantity_ReturnsOkResult()
        {
            // Arrange
            SetupUser("1");

            // Act
            var result = await _controller.UpdateQuantity(1, 5);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.UpdateQuantityAsync(1, 1, 5), Times.Once);
        }

        [Fact]
        public async Task RemoveFromCart_ReturnsOkResult()
        {
            // Arrange
            SetupUser("1");

            // Act
            var result = await _controller.RemoveFromCart(1);

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.RemoveFromCartAsync(1, 1), Times.Once);
        }

        [Fact]
        public async Task ClearCart_ReturnsOkResult()
        {
            // Arrange
            SetupUser("1");

            // Act
            var result = await _controller.ClearCart();

            // Assert
            Assert.IsType<OkResult>(result);
            _mockService.Verify(s => s.ClearCartAsync(1), Times.Once);
        }
    }
}
