using JobPortal.API.Common;
using JobPortal.API.Controllers;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Application.Interfaces.CoverLetters;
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
    public class CoverLetterControllerTests
    {
        private readonly Mock<ILogger<CoverLetterController>> _iloggerMock;
        private readonly Mock<ICoverLetterService> _coverLetterServiceMock;
        private readonly CoverLetterController _controller;
        public CoverLetterControllerTests()
        {
            _iloggerMock= new Mock<ILogger<CoverLetterController>>();
            _coverLetterServiceMock = new Mock<ICoverLetterService>();
            _controller=new CoverLetterController(_iloggerMock.Object, _coverLetterServiceMock.Object);

        }
        [Fact]
        public async Task UploadCoverLetter_ReturnsOk_WhenSuccess()
        {
            // Arrange
            int coverLetterId = 1;
            int applicantId = 2;
            string message = "Uploaded the cover letter successfully.";
            var dto = new FileUploadDto { ApplicantId = applicantId };

            var serviceResult = Result<int>.Success(coverLetterId, message);

            _coverLetterServiceMock
                .Setup(s => s.UpdateCoverLetterAsync(dto))
                .ReturnsAsync(serviceResult);

            // Act
            var response = await _controller.UploadCoverLetter(dto);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(coverLetterId, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task UploadCoverLetter_ReturnsBadRequest_WhenFails()
        {
            // Arrange
            int applicantId = 2;
            string message = "Validation error.";
            var dto = new FileUploadDto { ApplicantId = applicantId };

            var serviceResult = Result<int>.Fail(message);

            _coverLetterServiceMock
                .Setup(s => s.UpdateCoverLetterAsync(dto))
                .ReturnsAsync(serviceResult);

            // Act
            var response = await _controller.UploadCoverLetter(dto);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task UploadCoverLetter_ReturnsBadRequest_WhenException()
        {
            // Arrange
            int applicantId = 2;
            string message = "Unexpected error.";
            var dto = new FileUploadDto { ApplicantId = applicantId };

            _coverLetterServiceMock
                .Setup(s => s.UpdateCoverLetterAsync(dto))
                .ThrowsAsync(new Exception(message));

            // Act
            var response = await _controller.UploadCoverLetter(dto);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task ViewCoverLetter_ReturnsFile_WhenSuccess()
        {
            // Arrange
            int applicantId = 2;
            string message = "Success.";
            var fileBytes = new byte[] { 1, 2, 3 };
            var dto = new FileResponseDto
            {
                Id = applicantId,
                Content = fileBytes,
                FileName = "coverletter.pdf",
                ContentType = "application/pdf"
            };

            var serviceResult = Result<FileResponseDto>.Success(dto, message);

            _coverLetterServiceMock
                .Setup(s => s.GetCoverLetterFileAsync(applicantId))
                .ReturnsAsync(serviceResult);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act
            var response = await _controller.ViewCoverLetter(applicantId);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<FileContentResult>(response);
            Assert.Equal(dto.Content.Length, result.FileContents.Length);
            Assert.Equal(dto.Content, result.FileContents);
            Assert.Equal(dto.ContentType, result.ContentType);
        }

        [Fact]
        public async Task ViewCoverLetter_ReturnsNotFound_WhenFail()
        {
            // Arrange
            int applicantId = 99;
            string message = "Fail.";

            var serviceResult = Result<FileResponseDto>.Fail(message);

            _coverLetterServiceMock
                .Setup(s => s.GetCoverLetterFileAsync(applicantId))
                .ReturnsAsync(serviceResult);

            // Act
            var response = await _controller.ViewCoverLetter(applicantId);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task ViewCoverLetter_ReturnsBadRequest_WhenException()
        {
            // Arrange
            int applicantId = 5;
            string message = "Unexpected error.";

            _coverLetterServiceMock
                .Setup(s => s.GetCoverLetterFileAsync(applicantId))
                .ThrowsAsync(new Exception(message));

            // Act
            var response = await _controller.ViewCoverLetter(applicantId);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task DownloadCoverLetter_ReturnsOk_WhenSuccess()
        {
            // Arrange
            int applicantId = 2;
            string message = "Success.";
            var fileBytes = new byte[] { 1, 2, 3 };
            var dto = new FileResponseDto
            {
                Id = applicantId,
                Content = fileBytes,
                ContentType = "application/pdf",
                FileName = "coverletter.pdf"
            };

            var serviceResult = Result<FileResponseDto>.Success(dto, message);

            _coverLetterServiceMock
                .Setup(s => s.GetCoverLetterFileAsync(applicantId))
                .ReturnsAsync(serviceResult);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act
            var response = await _controller.ViewCoverLetter(applicantId);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<FileContentResult>(response);
            Assert.Equal(dto.Content, result.FileContents);
            Assert.Equal(dto.ContentType, result.ContentType);
        }

        [Fact]
        public async Task DownloadCoverLetter_ReturnsNotFound_WhenFail()
        {
            // Arrange
            int applicantId = 99;
            string message = "Fail.";

            var serviceResult = Result<FileResponseDto>.Fail(message);

            _coverLetterServiceMock
                .Setup(s => s.GetCoverLetterFileAsync(applicantId))
                .ReturnsAsync(serviceResult);

            // Act
            var response = await _controller.ViewCoverLetter(applicantId);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task DownloadCoverLetter_ReturnsBadRequest_WhenException()
        {
            // Arrange
            int applicantId = 5;
            string message = "Unexpected error.";

            _coverLetterServiceMock
                .Setup(s => s.GetCoverLetterFileAsync(applicantId))
                .ThrowsAsync(new Exception(message));

            // Act
            var response = await _controller.ViewCoverLetter(applicantId);

            // Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }



    }
}
