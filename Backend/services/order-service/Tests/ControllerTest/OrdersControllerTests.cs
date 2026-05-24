using Moq;
using Microsoft.AspNetCore.Mvc;
using OrderService.Controllers;
using OrderService.DTOs;
using OrderService.Models;
using OrderService.Services;
using Xunit;

namespace OrderService.Tests.ControllerTest
{
    public class OrdersControllerTests
    {
        private readonly Mock<IOrderService> _mockService;
        private readonly OrdersController _controller;

        public OrdersControllerTests()
        {
            _mockService = new Mock<IOrderService>();
            _controller = new OrdersController(_mockService.Object);
        }

        [Fact]
        public async Task GetOrders_ReturnsOkResult()
        {
            // Arrange
            _mockService.Setup(s => s.GetAll()).ReturnsAsync(new List<Order>());

            // Act
            var result = await _controller.GetAll();

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }
    }
}
