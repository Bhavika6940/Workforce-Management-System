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
            string username = "test-user";
            string password = "password";
            string accesstoken = "sample-access-token";
            string refreshtoken = "sample-refresh-token";
            
            var dto= new LoginDto { Username = username, Password = password };
            var responsedto=new LoginResponseDto 
            {
                AccessToken = accesstoken,
                RefreshToken = refreshtoken
            };
            var serviceResult = Result<LoginResponseDto>.Success(responsedto, "Logged in successfully");
            _authServiceMock
                .Setup(s=>s.LoginAsync(dto))
                .ReturnsAsync(serviceResult);
            var response= await _controller.Login(dto);
            Assert.NotNull(response);
            var Result=Assert.IsType<OkObjectResult>(response);
            var apiResponse=Assert.IsType<ApiResponse<LoginResponseDto>>(Result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(accesstoken, apiResponse.Data.AccessToken);
            Assert.Equal(refreshtoken, apiResponse.Data.RefreshToken);
            Assert.Equal("Logged in successfully", apiResponse.Message);
        }
        [Fact]
        public async Task Login_ReturnsUnauthorised_WhenSuccess()
        {
            string username = "wrong-user";
            string password = "wrong-password";
            

            var dto = new LoginDto { Username = username, Password = password };
           
            var serviceResult = Result<LoginResponseDto>.Fail( "Invalid credentials");
            _authServiceMock
                .Setup(s => s.LoginAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.Login(dto);
            Assert.NotNull(response);
            var Result = Assert.IsType<UnauthorizedObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<LoginResponseDto>>(Result.Value);
            Assert.False(apiResponse.Success);
            
            Assert.Equal("Invalid credentials", apiResponse.Message);
        }
        [Fact]
        public async Task Login_ReturnsBadRequest_WhenSuccess()
        {
            string username = "user";
            string password = "password";

            var dto = new LoginDto { Username = username, Password = password };
            _authServiceMock
                .Setup(s => s.LoginAsync(dto))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.Login(dto);
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<LoginResponseDto>>(Result.Value);
            Assert.False(apiResponse.Success);

            Assert.Equal("Unexpected error", apiResponse.Message);
        }

    }
}
