using Azure.Core;
using Castle.Core.Logging;
using JobPortal.API.Common;
using JobPortal.API.Controllers;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.Interfaces.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ProjectTests
{
    public class AuthControllerTests
    {
        private readonly Mock<ILogger<AuthController>> _iloggerMock;
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _iloggerMock = new Mock<ILogger<AuthController>>();
            _authServiceMock = new Mock<IAuthService>();
            _controller=new AuthController(_iloggerMock.Object, _authServiceMock.Object);
        }
        [Fact]
        public async Task Login_ReturnsOk_WhenSuccess()
        {
            // Arrange
            string username = "test-user";
            string password = "password";
            string accesstoken = "sample-access-token";
            string refreshtoken = "sample-refresh-token";
            string message = "Logged in successfully.";

            var dto = new LoginDto { Username = username, Password = password };
            var responsedto = new LoginResponseDto { AccessToken = accesstoken, RefreshToken = refreshtoken };

            var serviceResult = Result<LoginResponseDto>.Success(responsedto, message);

            _authServiceMock
                .Setup(s => s.LoginAsync(dto))
                .ReturnsAsync(serviceResult);

            // Act
            var response = await _controller.Login(dto);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<LoginResponseDto>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(accesstoken, apiResponse.Data.AccessToken);
            Assert.Equal(refreshtoken, apiResponse.Data.RefreshToken);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task Login_ReturnsUnauthorized_WhenFail()
        {
            // Arrange
            string username = "wrong-user";
            string password = "wrong-password";
            string message = "Invalid credentials.";

            var dto = new LoginDto { Username = username, Password = password };
            var serviceResult = Result<LoginResponseDto>.Fail(message);

            _authServiceMock
                .Setup(s => s.LoginAsync(dto))
                .ReturnsAsync(serviceResult);

            // Act
            var response = await _controller.Login(dto);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<UnauthorizedObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<LoginResponseDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task Login_ReturnsBadRequest_WithException()
        {
            // Arrange
            string username = "user";
            string password = "password";
            string message = "Unexpected error.";

            var dto = new LoginDto { Username = username, Password = password };

            _authServiceMock
                .Setup(s => s.LoginAsync(dto))
                .ThrowsAsync(new Exception(message));

            // Act
            var response = await _controller.Login(dto);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<LoginResponseDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task RefreshToken_ReturnsOk_WithSuccess()
        {
            // Arrange
            string refreshtoken = "old-valid-token";
            string accesstoken = "new-access-token";
            string refresh_token = "new-refreshed-token";
            string message = "Token refreshed successfully.";

            var dto = new RefreshTokenRequestDto { RefreshToken = refreshtoken };
            var responsedto = new LoginResponseDto { AccessToken = accesstoken, RefreshToken = refresh_token };

            var serviceResult = Result<LoginResponseDto>.Success(responsedto, message);

            _authServiceMock
                .Setup(s => s.RefreshTokenAsync(dto))
                .ReturnsAsync(serviceResult);

            // Act
            var response = await _controller.RefreshToken(dto);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<LoginResponseDto>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(accesstoken, apiResponse.Data.AccessToken);
            Assert.Equal(refresh_token, apiResponse.Data.RefreshToken);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task RefreshToken_ReturnsUnauthorized_WithFail()
        {
            // Arrange
            string refreshtoken = "invalid-token";
            string message = "Invalid token.";

            var dto = new RefreshTokenRequestDto { RefreshToken = refreshtoken };
            var serviceResult = Result<LoginResponseDto>.Fail(message);

            _authServiceMock
                .Setup(s => s.RefreshTokenAsync(dto))
                .ReturnsAsync(serviceResult);

            // Act
            var response = await _controller.RefreshToken(dto);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<UnauthorizedObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<LoginResponseDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task RefreshToken_ReturnsBadRequest_WithException()
        {
            // Arrange
            string refreshtoken = "valid-token";
            string message = "Unexpected error.";

            var dto = new RefreshTokenRequestDto { RefreshToken = refreshtoken };

            _authServiceMock
                .Setup(s => s.RefreshTokenAsync(dto))
                .ThrowsAsync(new Exception(message));

            // Act
            var response = await _controller.RefreshToken(dto);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<LoginResponseDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task Logout_ReturnsOk_WithSuccess()
        {
            // Arrange
            string message = "Logged out successfully.";
            var serviceResult = Result<bool>.Success(true, message);

            _authServiceMock
                .Setup(s => s.LogoutAsync())
                .ReturnsAsync(serviceResult);

            // Act
            var response = await _controller.Logout();

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<bool>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task Logout_ReturnsUnauthorized_WithFail()
        {
            // Arrange
            string message = "Token not found.";
            var serviceResult = Result<bool>.Fail(message);

            _authServiceMock
                .Setup(s => s.LogoutAsync())
                .ReturnsAsync(serviceResult);

            // Act
            var response = await _controller.Logout();

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<UnauthorizedObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<bool>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task Logout_ReturnsBadRequest_WithException()
        {
            // Arrange
            string message = "Unexpected error.";

            _authServiceMock
                .Setup(s => s.LogoutAsync())
                .ThrowsAsync(new Exception(message));

            // Act
            var response = await _controller.Logout();

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<bool>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task ResetPassword_ReturnsOk_WithSuccess()
        {
            // Arrange
            string username = "test-user";
            string newpassword = "new-password";
            string message = "Reset the password successfully.";

            var dto = new ResetPasswordDto { Username = username, NewPassword = newpassword };
            var serviceResult = Result<int>.Success(101, message);

            _authServiceMock
                .Setup(s => s.ResetPasswordAsync(dto))
                .ReturnsAsync(serviceResult);

            // Act
            var response = await _controller.ResetPassword(dto);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(101, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task ResetPassword_ReturnsNotFound_WithFail()
        {
            // Arrange
            string username = "wrong-user";
            string newpassword = "password";
            string message = "User not found.";

            var dto = new ResetPasswordDto { Username = username, NewPassword = newpassword };
            var serviceResult = Result<int>.Fail(message);

            _authServiceMock
                .Setup(s => s.ResetPasswordAsync(dto))
                .ReturnsAsync(serviceResult);

            // Act
            var response = await _controller.ResetPassword(dto);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task ResetPassword_ReturnsBadRequest_WithException()
        {
            // Arrange
            string username = "valid-user";
            string newpassword = "password";
            string message = "Unexpected error.";

            var dto = new ResetPasswordDto { Username = username, NewPassword = newpassword };

            _authServiceMock
                .Setup(s => s.ResetPasswordAsync(dto))
                .ThrowsAsync(new Exception(message));

            // Act
            var response = await _controller.ResetPassword(dto);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }



    }
}
