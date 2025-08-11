using Castle.Core.Logging;
using JobPortal.API.Common;
using JobPortal.API.Controllers;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.User;
using JobPortal.Application.Interfaces.Users;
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
    public class UserControllerTests
    {
        private readonly Mock<ILogger<UserController>> _iloggerMock;
        private readonly Mock<IUserService> _userServiceMock;
        private readonly UserController _controller;

        public UserControllerTests()
        {
            _iloggerMock = new Mock<ILogger<UserController>>();
            _userServiceMock = new Mock<IUserService>();
            _controller = new UserController(_iloggerMock.Object, _userServiceMock.Object);
        }
        [Fact]
        public async Task GetAllUsers_ReturnsOk_WhenSuccess()
        {
            int userId = 1;
            var filterDto = new UserFiltersDto();
            var responseData= new PaginatedResponse<UserListDto>(
                new List<UserListDto> { new UserListDto { Id = userId } },
                totalCount:1,
                pageNumber: 1,
                pageSize: 10);
            var serviceResult = Result<PaginatedResponse<UserListDto>>.Success(responseData);
            _userServiceMock
                .Setup(s=>s.GetAllAsync(filterDto))
                .ReturnsAsync(serviceResult);
            var response= await _controller.GetAllUsers(filterDto);
            var okResult=Assert.IsType<OkObjectResult>(response);
            var apiResponse=Assert.IsType<ApiResponse<PaginatedResponse<UserListDto>>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Single(apiResponse.Data.Data);

        }

        [Fact]
        public async Task GetAllUsers_NotFound_WhenFails()
        { 
            var filterDto = new UserFiltersDto();
            var serviceResult = Result<PaginatedResponse<UserListDto>>.Fail("No records are found");
            _userServiceMock
                .Setup(s => s.GetAllAsync(filterDto))
                .ReturnsAsync(serviceResult);
            var response=await _controller.GetAllUsers(filterDto);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<UserListDto>>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("No records are found", apiResponse.Message);

        }
        [Fact]
        public async Task GetAllUsers_ReturnsBadRequest_WhenException()
        {
            var filterDto = new UserFiltersDto();
            _userServiceMock
                .Setup(s => s.GetAllAsync(filterDto))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.GetAllUsers(filterDto);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<UserListDto>>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);

        }

        [Fact]
        public async Task GetByUserId_ReturnsOk_WhenSuccess()
        {
            var userId = 1;
            var dto = new UserDto { Id = userId, FirstName = "Alex" };
            var serviceResult = Result<UserDto>.Success(dto, "User Found");
            _userServiceMock
                .Setup(s => s.GetByUserIdAsync(userId))
                .ReturnsAsync(serviceResult);
            var response = await _controller.GetByUserId(userId);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<UserDto>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal("User Found", apiResponse.Message);
            Assert.Equal(dto.FirstName, apiResponse.Data.FirstName);


        }
        [Fact]
        public async Task GetByUserId_ReturnsNotFound_WhenFails()
        {
            var userId = 99;
            var dto = new UserDto { Id = userId, FirstName = "Joey" };
            var serviceResult = Result<UserDto>.Fail("Not Found");
            _userServiceMock
                .Setup(s => s.GetByUserIdAsync(userId))
                .ReturnsAsync(serviceResult);
            var response = await _controller.GetByUserId(userId);
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<UserDto>>(notFoundResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Not Found", apiResponse.Message);

        }
        [Fact]
        public async Task GetByUserId_ReturnsBadRequest_WhenException()
        {
            var userId = 5;
            _userServiceMock
                .Setup(s => s.GetByUserIdAsync(userId))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.GetByUserId(userId);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<UserDto>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);
        }
        [Fact]
        public async Task AddUser_ReturnsOk_WithSuccess()
        {
            string username = "testuser";
            var dto = new CreateUserDto { Username = username };
            var serviceResult = Result<int>.Success(1, "User Created");
            _userServiceMock
                .Setup(s => s.AddUserAsync(dto))
                .ReturnsAsync(serviceResult);

            var response = await _controller.AddUser(dto);
            Assert.NotNull(response);

            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(1, apiResponse.Data);
            Assert.Equal("User Created", apiResponse.Message);


        }
        [Fact]
        public async Task AddUser_ReturnsBadRequest_ServiceFails()
        {
            string username = "testuser";
            var dto = new CreateUserDto { Username = username };
            var serviceResult = Result<int>.Fail("Username already exists");

            _userServiceMock
                .Setup(s => s.AddUserAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.AddUser(dto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Username already exists", apiResponse.Message);

        }
        [Fact]
        public async Task AddUser_ReturnsBadRequest_WhenException()
        {
            var dto = new CreateUserDto { Username = "testuser" };
            _userServiceMock
                .Setup(s => s.AddUserAsync(dto))
                .Throws(new Exception("Unexpected error"));

            var response = await _controller.AddUser(dto) as BadRequestObjectResult;

            var apiResponse = Assert.IsType<ApiResponse<int>>(response.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);
        }
        [Fact]
        public async Task UpdateUser_ReturnsOk_WhenSuccess()
        {
            int userId = 1;
            var dto = new UpdateUserDto { Id = userId };
            var serviceResult = Result<int>.Success(userId, "Updated Successfully");
            _userServiceMock
                .Setup(s => s.UpdateUserAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.UpdateUser(dto);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(dto.Id, apiResponse.Data);
            Assert.Equal("Updated Successfully", apiResponse.Message);
        }

        [Fact]
        public async Task UpdateUser_ReturnsNotFound_WhenFails()
        {
            int userId = 99;
            var dto = new UpdateUserDto { Id = userId };
            var serviceResult = Result<int>.Fail("User doesn't exist");
            _userServiceMock
                .Setup(s => s.UpdateUserAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.UpdateUser(dto);
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(notFoundResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("User doesn't exist", apiResponse.Message);
        }

        [Fact]
        public async Task UpdateUser_ReturnsBadRequest_WhenException()
        {
            int userId = 5;
            var dto = new UpdateUserDto { Id = userId };
            _userServiceMock
                .Setup(s => s.UpdateUserAsync(dto))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.UpdateUser(dto);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);
        }
        [Fact]
        public async Task DeleteUser_ReturnsOk_WhenSuccess()
        {
            int userId = 1;
            var dto = new UserDto { Id = userId };
            var serviceResult = Result<int>.Success(userId, "Deleted Successfully");
            _userServiceMock
                .Setup(s => s.DeleteUsersync(userId))
                .ReturnsAsync(serviceResult);
            var response = await _controller.DeleteUser(userId) as OkObjectResult;
            Assert.NotNull(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(response.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(userId, apiResponse.Data);
            Assert.Equal("Deleted Successfully", apiResponse.Message);

        }
        [Fact]
        public async Task DeleteUser_ReturnsNotFound_WhenFails()
        {
            int userId = 99;
            var dto = new UserDto { Id = userId };
            var serviceResult = Result<int>.Fail("User not found");
            _userServiceMock
                .Setup(s => s.DeleteUsersync(userId))
                .ReturnsAsync(serviceResult);
            var response = await _controller.DeleteUser(userId) as NotFoundObjectResult;
            Assert.NotNull(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(response.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("User not found", apiResponse.Message);

        }
        [Fact]
        public async Task DeleteUser_ReturnsBadRequest_WhenException()
        {
            int userId = 5;
            var dto = new UserDto { Id = userId };
            _userServiceMock
                .Setup(s => s.DeleteUsersync(userId))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.DeleteUser(userId) as BadRequestObjectResult;
            Assert.NotNull(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(response.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);


        }


    }
}
