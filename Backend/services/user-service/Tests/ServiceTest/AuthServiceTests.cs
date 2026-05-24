using Microsoft.EntityFrameworkCore;
using UserService.Data;
using UserService.DTOs;
using UserService.Services;
using Xunit;

namespace UserService.Tests.ServiceTest
{
    public class AuthServiceTests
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
        public async Task Register_ReturnsUser_WhenEmailIsUnique()
        {
            // Arrange
            var context = GetDbContext();
            var service = new AuthService(context);
            var dto = new RegisterDto { Name = "Test User", Email = "test@example.com", Password = "password123" };

            // Act
            var result = await service.Register(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("test@example.com", result?.Email);
        }

        [Fact]
        public async Task Register_ReturnsNull_WhenEmailAlreadyExists()
        {
            // Arrange
            var context = GetDbContext();
            var service = new AuthService(context);
            var dto = new RegisterDto { Name = "Test User", Email = "test@example.com", Password = "password123" };
            await service.Register(dto); // Register first time

            // Act
            var result = await service.Register(dto); // Attempt duplicate

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task Login_ReturnsUser_WhenCredentialsAreValid()
        {
            // Arrange
            var context = GetDbContext();
            var service = new AuthService(context);
            var registerDto = new RegisterDto { Name = "Test User", Email = "test@example.com", Password = "password123" };
            await service.Register(registerDto);

            var loginDto = new LoginDto { Email = "test@example.com", Password = "password123" };

            // Act
            var result = await service.Login(loginDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("test@example.com", result?.Email);
        }

        [Fact]
        public async Task Login_ReturnsNull_WhenPasswordIsIncorrect()
        {
            // Arrange
            var context = GetDbContext();
            var service = new AuthService(context);
            var registerDto = new RegisterDto { Name = "Test User", Email = "test@example.com", Password = "password123" };
            await service.Register(registerDto);

            var loginDto = new LoginDto { Email = "test@example.com", Password = "wrongpassword" };

            // Act
            var result = await service.Login(loginDto);

            // Assert
            Assert.Null(result);
        }
    }
}
