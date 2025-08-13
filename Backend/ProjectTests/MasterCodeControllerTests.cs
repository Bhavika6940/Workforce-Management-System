using Castle.Core.Logging;
using DocumentFormat.OpenXml.Office2010.Excel;
using JobPortal.API.Common;
using JobPortal.API.Controllers;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.MasterCodes;
using JobPortal.Application.Interfaces.MasterCodes;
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
    public class MasterCodeControllerTests
    {
        private readonly Mock<ILogger<MasterCodeController>> _iloggerMock;
        private readonly Mock<IMasterCodeService> _masterCodeServiceMock;
        private readonly MasterCodeController _controller;
        public MasterCodeControllerTests()
        {
            _iloggerMock= new Mock<ILogger<MasterCodeController>>();
            _masterCodeServiceMock= new Mock<IMasterCodeService>();
            _controller = new MasterCodeController(_iloggerMock.Object,_masterCodeServiceMock.Object);   
        }
        [Fact]
        public async Task GetMasterCodes_ReturnsOk_WithSuccess()
        {
            //Arrange
            int id = 3;
            string codeType = "Department";
            string codeName = "IT";
            string message = "Fetched the records successfully.";
            var listdto = new List<MasterCodeDto>
            {
                new MasterCodeDto{Id=id, CodeType=codeType, CodeName=codeName}

            };
            
            var serviceResult = Result<List<MasterCodeDto>>.Success(listdto, message);
            
            _masterCodeServiceMock
                .Setup(s => s.GetMasterCodesByTypeAsync(codeType))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetMasterCodes(codeType);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse=Assert.IsType<ApiResponse<List<MasterCodeDto>>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            Assert.Equal(listdto, apiResponse.Data);


        }
        [Fact]
        public async Task GetMasterCodes_ReturnsBadRequest_WithFail()
        {
            //Arrange
            string codeType = "Invalid-Type"; 
            string message = "Records not found.";
            
            var serviceResult = Result<List<MasterCodeDto>>.Fail(message);
            
            _masterCodeServiceMock
                .Setup(s => s.GetMasterCodesByTypeAsync(codeType))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetMasterCodes(codeType);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<List<MasterCodeDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            


        }
        [Fact]
        public async Task GetMasterCodes_ReturnsBadRequest_WithException()
        {
            //Arrange
            string codeType = "Department";
            string message = "Unexpected error.";

            var serviceResult = Result<List<MasterCodeDto>>.Fail(message);
            
            _masterCodeServiceMock
                .Setup(s => s.GetMasterCodesByTypeAsync(codeType))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.GetMasterCodes(codeType);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<List<MasterCodeDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);



        }
        [Fact]
        public async Task AddMasterCode_ReturnsOk_WithSuccess()
        {
            //Arrange
            int mastercodeId = 5;
            string codeType = "Department";
            string codeName = "IT";
            string message = "Fetched the record successfully.";
            var dto = new CreateMasterCodeDto { CodeType = codeType, CodeName = codeName };
            
            var serviceResult = Result<int>.Success(mastercodeId, message);
            
            _masterCodeServiceMock
                .Setup(s => s.AddMasterCodeAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.AddMasterCode(dto);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            Assert.Equal(mastercodeId, apiResponse.Data);


        }
        [Fact]
        public async Task AddMasterCode_ReturnsBadRequest_WithFail()
        {
            //Arrange
            string codeType = "Invalid-type";
            string codeName = "Invalid";
            string message = "Validation failed.";
            var dto = new CreateMasterCodeDto { CodeType = codeType, CodeName = codeName };

            var serviceResult = Result<int>.Fail(message);
            
            _masterCodeServiceMock
                .Setup(s => s.AddMasterCodeAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.AddMasterCode(dto);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            


        }
        [Fact]
        public async Task AddMasterCode_ReturnsBadRequest_WithException()
        {
            //Arrange
            string codeType = "Department";
            string codeName = "HR";
            string message = "Unexpected error.";
            var dto = new CreateMasterCodeDto { CodeType = codeType, CodeName = codeName };

            
            _masterCodeServiceMock
                .Setup(s => s.AddMasterCodeAsync(dto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.AddMasterCode(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);



        }
        [Fact]
        public async Task UpdateMasterCode_ReturnsOk_WithSuccess()
        {
            //Arrange
            int id = 5;
            string displayname = "Opened";
            string message = "Updated the record successfully.";
            var dto = new UpdateMasterCodeDto { Id=id, DisplayName=displayname};

            var serviceResult = Result<int>.Success(dto.Id, message);
            
            _masterCodeServiceMock
                .Setup(s => s.UpdateMasterCodeAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.UpdateMasterCode(dto);

            //Assert
            Assert.NotNull(response);           
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            Assert.Equal(dto.Id, apiResponse.Data);


        }
        [Fact]
        public async Task UpdateMasterCode_ReturnsNotFound_WithFail()
        {
            //Arrange
            int id = 99;
            string displayname = "Opened";
            string message = "Record not found.";
            var dto = new UpdateMasterCodeDto { Id = id, DisplayName = displayname };

            var serviceResult = Result<int>.Fail(message);
            
            _masterCodeServiceMock
                .Setup(s => s.UpdateMasterCodeAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.UpdateMasterCode(dto);

            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            


        }
        [Fact]
        public async Task UpdateMasterCode_ReturnsBadRequest_WithException()
        {
            //Arrange
            int id = 9;
            string displayname = "Closed";
            string message = "Unexpected error.";
            var dto = new UpdateMasterCodeDto { Id = id, DisplayName = displayname };

            
            _masterCodeServiceMock
                .Setup(s => s.UpdateMasterCodeAsync(dto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.UpdateMasterCode(dto);

            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);



        }
        [Fact]
        public async Task DeleteMasterCode_ReturnsOk_WithSuccess()
        {
            //Arrange
            int id = 5;            
            string message = "Deleted the record successfully.";
            

            var serviceResult = Result<int>.Success(id, message);
            
            _masterCodeServiceMock
                .Setup(s => s.DeleteMasterCodeAsync(id))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.DeleteMasterCode(id);

            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            Assert.Equal(id, apiResponse.Data);


        }
        [Fact]
        public async Task DeleteMasterCode_ReturnsNotFound_WithSuccess()
        {
            //Arrange
            int id = 99;
            string message = "Record not found.";

            var serviceResult = Result<int>.Fail(message);
            
            _masterCodeServiceMock
                .Setup(s => s.DeleteMasterCodeAsync(id))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.DeleteMasterCode(id);
            
            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            


        }
        [Fact]
        public async Task DeleteMasterCode_ReturnsBadRequest_WithSuccess()
        {
            int id = 9;
            string message = "Unexpected error.";

            var serviceResult = Result<int>.Fail(message);
            
            _masterCodeServiceMock
                .Setup(s => s.DeleteMasterCodeAsync(id))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.DeleteMasterCode(id);
            
            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);



        }

    }
}
