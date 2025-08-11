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
            int resumeId = 5;
            int applicantId = 4;
            var dto = new FileUploadDto { ApplicantId = applicantId };
            var serviceResult = Result<int>.Success(resumeId, "Resume uploaded successfully");
            _resumeServiceMock
                .Setup(s => s.UpdateResumeAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.UploadResume(dto);
            Assert.NotNull(response);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(resumeId, apiResponse.Data);
            Assert.Equal("Resume uploaded successfully", apiResponse.Message);
        }
        [Fact]
        public async Task UploadResume_ReturnsBadRequest_WithFail()
        {
            int applicantId = 4;
            var dto = new FileUploadDto { ApplicantId = applicantId };
            var serviceResult = Result<int>.Fail("Validation error");
            _resumeServiceMock
                .Setup(s => s.UpdateResumeAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.UploadResume(dto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Validation error", apiResponse.Message);
        }
        [Fact]
        public async Task UploadResume_ReturnsBadRequest_WithException()
        {
            int applicantId = 4;
            var dto = new FileUploadDto { ApplicantId = applicantId };

            _resumeServiceMock
                .Setup(s => s.UpdateResumeAsync(dto))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.UploadResume(dto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);
        }
        [Fact]
        public async Task ViewResume_ReturnFile_WhenSuccess()
        {
            int applicantId = 4;
            var fileBytes = new byte[] { 1, 2, 3 };
            var dto = new FileResponseDto
            {
                Id = applicantId,
                Content = fileBytes,
                ContentType = "application/pdf",
                FileName = "resume.pdf"
            };
            var serviceResult = Result<FileResponseDto>.Success(dto, "Success");
            _resumeServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ReturnsAsync(serviceResult);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()

            };
            var response = await _controller.ViewResume(applicantId);
            var fileResult = Assert.IsType<FileContentResult>(response);
            Assert.Equal(fileBytes, fileResult.FileContents);
            Assert.Equal("application/pdf", fileResult.ContentType);
        }
        [Fact]
        public async Task ViewResume_ReturnNotFound_WhenFail()
        {
            int applicantId = 4;

            var dto = new FileResponseDto
            {
                Id = applicantId,
                ContentType = "application/pdf"

            };
            var serviceResult = Result<FileResponseDto>.Fail("Not found");
            _resumeServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ReturnsAsync(serviceResult);

            var response = await _controller.ViewResume(applicantId);
            Assert.NotNull(response);
            var Result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Not found", apiResponse.Message);

        }
        [Fact]
        public async Task ViewResume_ReturnBadRequest_WhenException()
        {
            int applicantId = 4;

            var dto = new FileResponseDto
            {
                Id = applicantId,
                ContentType = "application/pdf"

            };

            _resumeServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ThrowsAsync(new Exception("Unexpected error"));

            var response = await _controller.ViewResume(applicantId);
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);

        }
        [Fact]
        public async Task DownloadResume_ReturnsFile_WhenSuccess()
        {
            int applicantId = 4;
            var content = new byte[] { 1, 2, 3, 4 };
            var dto = new FileResponseDto
            {
                Id = applicantId,
                Content = content,
                ContentType = "application/pdf"
            };
            var serviceResult = Result<FileResponseDto>.Success(dto, "Success");
            _resumeServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ReturnsAsync(serviceResult);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
            var response = await _controller.DownloadResume(applicantId);
            Assert.NotNull(response);
            var fileResult = Assert.IsType<FileContentResult>(response);
            Assert.Equal(dto.ContentType, fileResult.ContentType);
            Assert.Equal(dto.Content, fileResult.FileContents);
        }
        [Fact]
        public async Task DownloadResume_ReturnsNotFound_WhenFails()
        {
            int applicantId = 99;

            var dto = new FileResponseDto
            {
                Id = applicantId,
                ContentType = "application/pdf"
            };
            var serviceResult = Result<FileResponseDto>.Fail("Not found");
            _resumeServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ReturnsAsync(serviceResult);

            var response = await _controller.DownloadResume(applicantId);
            Assert.NotNull(response);
            var Result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Not found", apiResponse.Message);

        }
        [Fact]
        public async Task DownloadResume_ReturnsBadRequest_WhenException()
        {
            int applicantId = 99;

            var dto = new FileResponseDto
            {
                Id = applicantId,
                ContentType = "application/pdf"
            };

            _resumeServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ThrowsAsync(new Exception("Unexpected error"));

            var response = await _controller.DownloadResume(applicantId);
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);

        }
    }
}
