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
            //Arrange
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
            
            //Act
            var response= await _controller.GetAllUsers(filterDto);
            
            //Assert
            var result=Assert.IsType<OkObjectResult>(response);
            var apiResponse=Assert.IsType<ApiResponse<PaginatedResponse<UserListDto>>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Single(apiResponse.Data.Data);

        }

        [Fact]
        public async Task GetAllUsers_NotFound_WhenFails()
        { 
            //Arrange
            var filterDto = new UserFiltersDto();
            string message = "No records are found.";
            
            var serviceResult = Result<PaginatedResponse<UserListDto>>.Fail(message);
            
            _userServiceMock
                .Setup(s => s.GetAllAsync(filterDto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response=await _controller.GetAllUsers(filterDto);
            
            //Assert
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<UserListDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task GetAllUsers_ReturnsBadRequest_WhenException()
        {
            //Arrange
            var filterDto = new UserFiltersDto();
            string message = "Unexpected error.";
            
            _userServiceMock
                .Setup(s => s.GetAllAsync(filterDto))
                .ThrowsAsync(new Exception(message));
            
            //Act
            var response = await _controller.GetAllUsers(filterDto);
            
            //Assert
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<UserListDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }

        [Fact]
        public async Task GetByUserId_ReturnsOk_WhenSuccess()
        {
            //Arrange
            var userId = 1;
            var firstname = "Alex";
            var message = "User Found.";
            var dto = new UserDto { Id = userId, FirstName = firstname };
            
            var serviceResult = Result<UserDto>.Success(dto, message);
            
            _userServiceMock
                .Setup(s => s.GetByUserIdAsync(userId))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.GetByUserId(userId);
            
            //Assert
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<UserDto>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            Assert.Equal(dto.FirstName, apiResponse.Data.FirstName);


        }
        [Fact]
        public async Task GetByUserId_ReturnsNotFound_WhenFails()
        {
            //Arrange
            var userId = 99;
            var firstname = "Joey";
            var dto = new UserDto { Id = userId, FirstName = firstname };
            var message = "Record not Found.";

            var serviceResult = Result<UserDto>.Fail(message);
            
            _userServiceMock
                .Setup(s => s.GetByUserIdAsync(userId))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.GetByUserId(userId);
            
            
            //Assert
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<UserDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task GetByUserId_ReturnsBadRequest_WhenException()
        {
            //Arrange
            var userId = 5;
            string message = "Unexpected error.";
            
            _userServiceMock
                .Setup(s => s.GetByUserIdAsync(userId))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.GetByUserId(userId);

            //Assert
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<UserDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task AddUser_ReturnsOk_WithSuccess()
        {
            //Arrange
            string username = "testuser";
            int id = 1;
            string message = "User Created.";
            var dto = new CreateUserDto { Username = username };
            
            var serviceResult = Result<int>.Success(id, message);
            
            _userServiceMock
                .Setup(s => s.AddUserAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.AddUser(dto);
            
            //Assert
            Assert.NotNull(response);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(id, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task AddUser_ReturnsBadRequest_ServiceFails()
        {
            //Arrange
            string username = "testuser";
            string message = "Username already exists.";
            var dto = new CreateUserDto { Username = username };
            
            var serviceResult = Result<int>.Fail(message);

            _userServiceMock
                .Setup(s => s.AddUserAsync(dto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.AddUser(dto);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task AddUser_ReturnsBadRequest_WhenException()
        {
            //Arrange
            var dto = new CreateUserDto { Username = "testuser" };
            string message = "Unexpected error.";
            _userServiceMock
                .Setup(s => s.AddUserAsync(dto))
                .Throws(new Exception(message));

            //Act
            var response = await _controller.AddUser(dto) as BadRequestObjectResult;

            //Assert
            var apiResponse = Assert.IsType<ApiResponse<int>>(response.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task UpdateUser_ReturnsOk_WhenSuccess()
        {
            //Arrange
            int userId = 1;
            string message = "Updated Successfully.";
            var dto = new UpdateUserDto { Id = userId };
            
            var serviceResult = Result<int>.Success(userId, message);
            
            _userServiceMock
                .Setup(s => s.UpdateUserAsync(dto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.UpdateUser(dto);
            
            //Assert
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(dto.Id, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task UpdateUser_ReturnsNotFound_WhenFails()
        {
            //Arrange
            int userId = 99;
            string message = "User doesn't exist.";
            var dto = new UpdateUserDto { Id = userId };
            
            var serviceResult = Result<int>.Fail(message);
            
            _userServiceMock
                .Setup(s => s.UpdateUserAsync(dto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.UpdateUser(dto);
            
            //Assert
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task UpdateUser_ReturnsBadRequest_WhenException()
        {
            //Arrange
            int userId = 5;
            string message = "Unexpected error.";
            var dto = new UpdateUserDto { Id = userId };
            
            _userServiceMock
                .Setup(s => s.UpdateUserAsync(dto))
                .ThrowsAsync(new Exception(message));
            
            //Act
            var response = await _controller.UpdateUser(dto);
            
            //Assert
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task DeleteUser_ReturnsOk_WhenSuccess()
        {
            //Arrange
            int userId = 1;
            string message = "Deleted Successfully.";
            var dto = new UserDto { Id = userId };
            
            var serviceResult = Result<int>.Success(userId, message);
            
            _userServiceMock
                .Setup(s => s.DeleteUsersync(userId))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.DeleteUser(userId) as OkObjectResult;
            
            //Assert
            Assert.NotNull(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(response.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(userId, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task DeleteUser_ReturnsNotFound_WhenFails()
        {
            //Arrange
            int userId = 99;
            string message = "User not found.";
            var dto = new UserDto { Id = userId };
            
            var serviceResult = Result<int>.Fail(message);
            
            _userServiceMock
                .Setup(s => s.DeleteUsersync(userId))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.DeleteUser(userId) as NotFoundObjectResult;
            
            //Assert
            Assert.NotNull(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(response.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task DeleteUser_ReturnsBadRequest_WhenException()
        {
            //Arrange
            int userId = 5;
            var dto = new UserDto { Id = userId };
            string message = "Unexpected error";
            
            _userServiceMock
                .Setup(s => s.DeleteUsersync(userId))
                .ThrowsAsync(new Exception(message));
            
            //Act
            var response = await _controller.DeleteUser(userId) as BadRequestObjectResult;
            
            //Assert
            Assert.NotNull(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(response.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);


        }


    }
}
