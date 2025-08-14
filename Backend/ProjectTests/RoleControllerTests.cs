using JobPortal.API.Common;
using JobPortal.API.Controllers;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.Role;
using JobPortal.Application.Interfaces.Roles;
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
    public class RoleControllerTests
    {
        private readonly Mock<ILogger<RoleController>> _iloggerMock;
        private readonly Mock<IRoleService> _roleServiceMock;
        private readonly RoleController _controller;

        public RoleControllerTests()
        {
            _iloggerMock = new Mock<ILogger<RoleController>>();
            _roleServiceMock = new Mock<IRoleService>();
            _controller=new RoleController(_iloggerMock.Object, _roleServiceMock.Object);   
        }
        [Fact]
        public async Task GetAllRolesWithPermissions_ReturnsOk_WithSuccess()
        {
            //Arrange
            int id = 1;
            string name = "Joey";
            string message = "Fetched the records successfully.";
            var dto = new List<RoleListDto> { new RoleListDto { Id = id, Name = name } };

            var serviceResult = Result<List<RoleListDto>>.Success(dto, message);

            _roleServiceMock
                .Setup(s => s.GetAllAsync())
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetAllRolesWithPermissions();

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<List<RoleListDto>>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(dto, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task GetAllRolesWithPermissions_ReturnsBadRequest_WithFail()
        {
            //Arrange
            string message = "Record not found.";

            var serviceResult = Result<List<RoleListDto>>.Fail(message);

            _roleServiceMock
                .Setup(s => s.GetAllAsync())
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetAllRolesWithPermissions();

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<List<RoleListDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task GetAllRolesWithPermissions_ReturnsBadRequest_WithException()
        {
            //Arrange
            string message = "Unexpected error.";

            var serviceResult = Result<List<RoleListDto>>.Fail(message);

            _roleServiceMock
                .Setup(s => s.GetAllAsync())
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.GetAllRolesWithPermissions();

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<List<RoleListDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task GetByRoleIdWithPermissions_ReturnsOk_WithSuccess()
        {
            //Arrange
            int id = 1;
            string name = "Joey";
            string message = "Fetched the record successfully.";
            var dto =  new RoleDto { Id = id, Name = name } ;

            var serviceResult = Result<RoleDto>.Success(dto, message);

            _roleServiceMock
                .Setup(s => s.GetByRoleIdAsync(id))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetByRoleIdWithPermissions(id);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<RoleDto>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(dto, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task GetByRoleIdWithPermissions_ReturnsNotFound_WithFail()
        {
            //Arrange
            int id = 99;
            string message = "Record not found.";
            
            var serviceResult = Result<RoleDto>.Fail(message);

            _roleServiceMock
                .Setup(s => s.GetByRoleIdAsync(id))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetByRoleIdWithPermissions(id);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<RoleDto>>(result.Value);
            Assert.False(apiResponse.Success);        
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task GetByRoleIdWithPermissions_ReturnsBadRequest_WithException()
        {
            //Arrange
            int id = 5;
            string message = "Unexpected error.";

            _roleServiceMock
                .Setup(s => s.GetByRoleIdAsync(id))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.GetByRoleIdWithPermissions(id);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<RoleDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task AddRoleWithPermission_ReturnsOk_WithSuccess()
        {
            //Arrange
            int roleId = 5;
            string name = "Joey";
            string message = "Added the record successfully.";
            var dto = new CreateRoleDto { Name = name };

            var serviceResult = Result<int>.Success(roleId, message);

            _roleServiceMock
                .Setup(s => s.AddRoleAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.AddRoleWithPermission(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(roleId, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task AddRoleWithPermission_ReturnsBadRequest_WithFail()
        {
            //Arrange
            string name = "Invalid-name";
            string message = "Role already exist.";
            var dto = new CreateRoleDto { Name = name };

            var serviceResult = Result<int>.Fail( message);

            _roleServiceMock
                .Setup(s => s.AddRoleAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.AddRoleWithPermission(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task AddRoleWithPermission_ReturnsBadRequest_WithException()
        {
            //Arrange
            string name = "valid-name";
            string message = "Unexpected error.";
            var dto = new CreateRoleDto { Name = name };

            _roleServiceMock
                .Setup(s => s.AddRoleAsync(dto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.AddRoleWithPermission(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task UpdateRoleAndPermission_ReturnsOk_WithSuccess()
        {
            //Arrange
            int roleId = 5;
            string displayname = "User";
            string message = "Updated the record successfully.";
            var dto = new UpdateRoleDto { Id = roleId, DisplayName = displayname };

            var serviceResult = Result<int>.Success(roleId, message);

            _roleServiceMock
                .Setup(s => s.UpdateRoleAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.UpdateRoleAndPermission(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(roleId, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task UpdateRoleAndPermission_ReturnsNotFound_WithFail()
        {
            //Arrange
            int roleId = 99;
            string displayname = "Invalid-user";
            string message = "Record not found.";
            var dto = new UpdateRoleDto { Id = roleId, DisplayName = displayname };

            var serviceResult = Result<int>.Fail(message);

            _roleServiceMock
                .Setup(s => s.UpdateRoleAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.UpdateRoleAndPermission(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task UpdateRoleAndPermission_ReturnsBadRequest_WithException()
        {
            //Arrange
            int roleId = 8;
            string displayname = "User";
            string message = "Unexpected error.";
            var dto = new UpdateRoleDto { Id = roleId, DisplayName = displayname };

            _roleServiceMock
                .Setup(s => s.UpdateRoleAsync(dto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.UpdateRoleAndPermission(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task DeleteRoleAndPermission_ReturnsOk_WithSuccess()
        {
            //Arrange
            int roleId = 5;
            string message = "Deleted the record successfully.";

            var serviceResult = Result<int>.Success(roleId, message);

            _roleServiceMock
                .Setup(s => s.DeleteRoleAsync(roleId))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.DeleteRoleAndPermission(roleId);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(roleId, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task DeleteRoleAndPermission_ReturnsNotFound_WithFail()
        {
            //Arrange
            int roleId = 5;
            string message = "Record not found.";

            var serviceResult = Result<int>.Fail( message);

            _roleServiceMock
                .Setup(s => s.DeleteRoleAsync(roleId))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.DeleteRoleAndPermission(roleId);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task DeleteRoleAndPermission_ReturnsBadRequest_WithException()
        {
            //Arrange
            int roleId = 5;
            string message = "Unexpected error.";

            _roleServiceMock
                .Setup(s => s.DeleteRoleAsync(roleId))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.DeleteRoleAndPermission(roleId);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
    }
}
