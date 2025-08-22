using Microsoft.Extensions.Logging;
using JobPortal.API.Controllers;    
using Moq;
using JobPortal.Application.Interfaces.Menus;
using JobPortal.Application.DTOs.Menus;
using JobPortal.Application.Common;
using Microsoft.AspNetCore.Mvc;
using JobPortal.API.Common;


namespace JobPortal.Tests.UnitTests.Controller
{
    public class MenuControllerTests
    {
        private  readonly Mock<ILogger<MenuController>> _logger;
        private  readonly MenuController _controller;
        private readonly Mock<IMenuService> _mockMenuService;

        public MenuControllerTests()
        {
            _logger = new Mock<ILogger<MenuController>>();
            _mockMenuService = new Mock<IMenuService>();
            _controller = new MenuController(_logger.Object, _mockMenuService.Object);
        }

        [Fact]
        public async Task GetMenus_ReturnsOk_WithSuccess()
        {
            // Arrange
            string title = "User Report";
            string icon = "bar-chart";
            string message = "Menus retrieved successfully.";
            var mockMenuList = new List<MenuDto>
            {
                new MenuDto { Icon = icon, Title = title }
            };
            
            var serviceResult = Result<List<MenuDto>>.Success(mockMenuList, message);
            
            _mockMenuService
                .Setup(s=>s.GetUserMenuAsync())
                .ReturnsAsync(serviceResult);

            // Act
            var response = await _controller.GetMenus();

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<List<MenuDto>>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Single(apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task GetMenus_ReturnsBadRequest_WithFail()
        {
            // Arrange
            string title = "invalid-title";
            string icon = "invalid-icon";
            string message = "Validation error.";
            var mockMenuList = new List<MenuDto>
            {
                new MenuDto { Icon = icon, Title = title }
            };

            var serviceResult = Result<List<MenuDto>>.Fail(message);

            _mockMenuService
                .Setup(s => s.GetUserMenuAsync())
                .ReturnsAsync(serviceResult);

            // Act
            var response = await _controller.GetMenus();

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<List<MenuDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task GetMenus_ReturnsBadRequest_WithException()
        {
            // Arrange
            string message = "Unexpected error.";

            _mockMenuService
                .Setup(s => s.GetUserMenuAsync())
                .ThrowsAsync(new Exception(message));

            // Act
            var response = await _controller.GetMenus();

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<List<MenuDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

    }
}
