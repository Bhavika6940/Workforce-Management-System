using JobPortal.API.Common;
using JobPortal.API.Controllers;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Application.Interfaces.Resumes;
using Microsoft.AspNetCore.Http;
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
    public class ResumeControllerTests
    {
        private readonly Mock<ILogger<ResumeController>> _iloggerMock;
        private readonly Mock<IResumeService> _resumeServiceMock;
        private readonly ResumeController _controller;
        public ResumeControllerTests()
        {
            _iloggerMock = new Mock<ILogger<ResumeController>>();
            _resumeServiceMock = new Mock<IResumeService>();
            _controller = new ResumeController(_iloggerMock.Object, _resumeServiceMock.Object);

        }
        [Fact]
        public async Task UploadResume_ReturnsOk_WithSuccess()
        {
            //Arrange
            int resumeId = 5;
            int applicantId = 4;
            string message = "Resume uploaded successfully.";
            var dto = new FileUploadDto { ApplicantId = applicantId };
            
            var serviceResult = Result<int>.Success(resumeId, message);
            
            _resumeServiceMock
                .Setup(s => s.UpdateResumeAsync(dto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.UploadResume(dto);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(resumeId, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task UploadResume_ReturnsBadRequest_WithFail()
        {
            //Arrange
            int applicantId = 4;
            var dto = new FileUploadDto { ApplicantId = applicantId };
            string message = "Validation failed.";


            var serviceResult = Result<int>.Fail(message);
            
            _resumeServiceMock
                .Setup(s => s.UpdateResumeAsync(dto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.UploadResume(dto);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task UploadResume_ReturnsBadRequest_WithException()
        {
            //Arrange
            int applicantId = 4;
            var dto = new FileUploadDto { ApplicantId = applicantId };
            string message = "Unexpected error.";
            
            _resumeServiceMock
                .Setup(s => s.UpdateResumeAsync(dto))
                .ThrowsAsync(new Exception(message));
            
            //Act
            var response = await _controller.UploadResume(dto);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task ViewResume_ReturnFile_WhenSuccess()
        {
            //Arrange
            int applicantId = 4;
            var fileBytes = new byte[] { 1, 2, 3 };
            string fileName = "resume.pdf";
            string contentType = "application/pdf";
            string message = "Success.";
            var dto = new FileResponseDto
            {
                Id = applicantId,
                Content = fileBytes,
                ContentType = contentType,
                FileName = fileName
            };
            
            var serviceResult = Result<FileResponseDto>.Success(dto,message);
            
            _resumeServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ReturnsAsync(serviceResult);
            
            //Act
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()

            };
            var response = await _controller.ViewResume(applicantId);

            //Assert
            Assert.NotNull(response);
            var fileResult = Assert.IsType<FileContentResult>(response);
            Assert.Equal(fileBytes, fileResult.FileContents);
            Assert.Equal(dto.ContentType, fileResult.ContentType);
        }
        [Fact]
        public async Task ViewResume_ReturnNotFound_WhenFail()
        {
            //Arrange
            int applicantId = 4;
            string contentType = "application/pdf";
            string message = "Record not found.";
            var dto = new FileResponseDto
            {
                Id = applicantId,
                ContentType = contentType

            };

            var serviceResult = Result<FileResponseDto>.Fail(message);
            
            _resumeServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.ViewResume(applicantId);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task ViewResume_ReturnBadRequest_WhenException()
        {
            //Arrange
            int applicantId = 4;
            string message = "Unexpected error.";
            string contentType = "application/pdf";
            var dto = new FileResponseDto
            {
                Id = applicantId,
                ContentType = contentType

            };

            _resumeServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.ViewResume(applicantId);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task DownloadResume_ReturnsFile_WhenSuccess()
        {
            //Arrange
            int applicantId = 4;
            var content = new byte[] { 1, 2, 3, 4 };
            string message = "Success.";
            string contentType = "application/pdf";
            var dto = new FileResponseDto
            {
                Id = applicantId,
                Content = content,
                ContentType = contentType
            };
            
            var serviceResult = Result<FileResponseDto>.Success(dto, message);
            
            _resumeServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ReturnsAsync(serviceResult);
            
            //Act
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
            var response = await _controller.DownloadResume(applicantId);
           
            //Assert
            Assert.NotNull(response);
            var fileResult = Assert.IsType<FileContentResult>(response);
            Assert.Equal(dto.ContentType, fileResult.ContentType);
            Assert.Equal(dto.Content, fileResult.FileContents);
        }
        [Fact]
        public async Task DownloadResume_ReturnsNotFound_WhenFails()
        {
            //Arrange
            int applicantId = 99;
            string message= "Record not found.";
            var dto = new FileResponseDto
            {
                Id = applicantId,
                ContentType = "application/pdf"
            };

            var serviceResult = Result<FileResponseDto>.Fail(message);
            
            _resumeServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.DownloadResume(applicantId);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task DownloadResume_ReturnsBadRequest_WhenException()
        {
            //Arrange
            int applicantId = 99;
            string contentType = "application/pdf";
            string message = "Unexpected error.";
            var dto = new FileResponseDto
            {
                Id = applicantId,
                ContentType = contentType
            };

            _resumeServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.DownloadResume(applicantId);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
    }
}
