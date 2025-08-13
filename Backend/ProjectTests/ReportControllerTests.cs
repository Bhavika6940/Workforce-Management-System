using Castle.Core.Logging;
using JobPortal.API.Controllers;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.DTOs.Reports;
using JobPortal.Application.Interfaces.Reports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JobPortal.API.Common;
namespace ProjectTests
{
    public class ReportControllerTests
    {
        private readonly Mock<ILogger<ReportController>> _iloggerMock;
        private readonly Mock<IReportService> _reportServiceMock;
        private readonly ReportController _controller;
        public ReportControllerTests()
        {
            _iloggerMock = new Mock<ILogger<ReportController>>();
            _reportServiceMock = new Mock<IReportService>();
            _controller=new ReportController(_iloggerMock.Object, _reportServiceMock.Object);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
        
            }

        [Fact]
        public async Task GetOpenPositionsReport_ReturnsFile_WithSuccess()
        {
            //Arrange
            var fileBytes = new byte[] { 1, 2, 3 };
            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            var fileName = "Report.xlsx";
            string message = "File fetched successfully.";
            var responseFile = new FileResponseDto
            {
                FileName = fileName,
                ContentType = contentType,
                Content = fileBytes
            };

            var serviceResult = Result<FileResponseDto>.Success(responseFile,message);
            
            _reportServiceMock
                .Setup(s => s.GenerateOpenJobPositionsExcelAsync())
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.GetOpenPositionsReport();
            
            //Assert
            Assert.NotNull(response);
            var fileResult = Assert.IsType<FileContentResult>(response);
            Assert.Equal(responseFile.ContentType, fileResult.ContentType);
            Assert.Equal(responseFile.FileName, fileResult.FileDownloadName);
            Assert.Equal(responseFile.Content, fileResult.FileContents);
            Assert.True(_controller.Response.Headers.ContainsKey("Content-Disposition"));
            Assert.Contains(responseFile.FileName, _controller.Response.Headers["Content-Disposition"].ToString());
           
        }
        [Fact]
        public async Task GetOpenPositionsReport_ReturnsBadRequest_WithFail()
        {
            //Arrange
            string message = "Fail to fetch the file.";
            
            var serviceResult = Result<FileResponseDto>.Fail(message);
            
            _reportServiceMock
                .Setup(s => s.GenerateOpenJobPositionsExcelAsync())
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.GetOpenPositionsReport();
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<List<OpenJobPositionReportDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task GetOpenPositionsReport_ReturnsBadRequest_WithException()
        {
            //Arrange
            string message = "Unexpected error";
            
            var serviceResult = Result<FileResponseDto>.Fail(message);
            
            _reportServiceMock
                .Setup(s => s.GenerateOpenJobPositionsExcelAsync())
                .ThrowsAsync(new Exception(message));
            
            //Act
            var response = await _controller.GetOpenPositionsReport();
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<List<OpenJobPositionReportDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }


    }
}
