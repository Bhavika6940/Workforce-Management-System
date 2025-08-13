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
            string message = "Fetched the records successfully";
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
    }
}
