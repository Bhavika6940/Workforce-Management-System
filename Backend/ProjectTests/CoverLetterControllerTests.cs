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
            int coverLetterId = 1;
            int applicantId = 2;
            var dto = new FileUploadDto { ApplicantId = applicantId };
            var serviceResult = Result<int>.Success(coverLetterId, "Uploaded the cover letter successfully");
            _coverLetterServiceMock
                .Setup(s => s.UpdateCoverLetterAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.UploadCoverLetter(dto);
            Assert.NotNull(response);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(coverLetterId, apiResponse.Data);
            Assert.Equal("Uploaded the cover letter successfully", apiResponse.Message);



        }
        [Fact]
        public async Task UploadCoverLetter_ReturnsBadRequest_WhenFails()
        {

            int applicantId = 2;
            var dto = new FileUploadDto { ApplicantId = applicantId };
            var serviceResult = Result<int>.Fail("Validation error");
            _coverLetterServiceMock
                .Setup(s => s.UpdateCoverLetterAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.UploadCoverLetter(dto);
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);

            Assert.Equal("Validation error", apiResponse.Message);

        }
        [Fact]
        public async Task UploadCoverLetter_ReturnsBadRequest_WhenException()
        {

            int applicantId = 2;
            var dto = new FileUploadDto { ApplicantId = applicantId };

            _coverLetterServiceMock
                .Setup(s => s.UpdateCoverLetterAsync(dto))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.UploadCoverLetter(dto);
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);

            Assert.Equal("Unexpected error", apiResponse.Message);



        }
        [Fact]
        public async Task ViewCoverLetter_ReturnsFile_WhenSuccess()
        {
            int applicantId = 2;
            var fileBytes = new byte[] { 1, 2, 3 };
            var dto = new FileResponseDto
            {
                Id = applicantId,
                Content = fileBytes,
                FileName = "coverletter.pdf",
                ContentType = "application/pdf"
            };

            var serviceResult = Result<FileResponseDto>.Success(dto, "Success");
            _coverLetterServiceMock
                .Setup(s => s.GetCoverLetterFileAsync(applicantId))
                .ReturnsAsync(serviceResult);
            var callResult = await _coverLetterServiceMock.Object.GetCoverLetterFileAsync(applicantId);
            Console.WriteLine($"Mock returned IsSuccess: {callResult.IsSuccess}, Content length: {callResult.Data?.Content?.Length}");

            _controller.ControllerContext = new ControllerContext()
            {
                HttpContext = new DefaultHttpContext()
            };

            var response = await _controller.ViewCoverLetter(applicantId);
            Assert.NotNull(response);
            var Result = Assert.IsType<FileContentResult>(response);
            Assert.Equal(dto.Content.Length, Result.FileContents.Length);
            Assert.Equal(dto.Content, Result.FileContents);
            Assert.Equal(dto.ContentType, Result.ContentType);

        }
        [Fact]
        public async Task ViewCoverLetter_ReturnsNotFound_WhenFail()
        {
            int applicantId = 99;
            var dto = new FileResponseDto
            {
                Id = applicantId

            };

            var serviceResult = Result<FileResponseDto>.Fail("Fail");
            _coverLetterServiceMock
                .Setup(s => s.GetCoverLetterFileAsync(applicantId))
                .ReturnsAsync(serviceResult);
            var response = await _controller.ViewCoverLetter(applicantId);
            Assert.NotNull(response);
            var Result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Fail", apiResponse.Message);

        }
        [Fact]
        public async Task ViewCoverLetter_ReturnsBadRequest_WhenException()
        {
            int applicantId = 5;

            _coverLetterServiceMock
                .Setup(s => s.GetCoverLetterFileAsync(applicantId))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.ViewCoverLetter(applicantId);
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);

        }
        [Fact]
        public async Task DownloadCoverLetter_ReturnsOk_WhenSuccess()
        {
            int applicantId = 2;
            var fileBytes = new byte[] { 1, 2, 3 };
            var dto = new FileResponseDto
            {
                Id = applicantId,
                Content = fileBytes,
                ContentType = "application/pdf",
                FileName = "coverletter.pdf"
            };

            var serviceResult = Result<FileResponseDto>.Success(dto, "Success");
            _coverLetterServiceMock
                .Setup(s => s.GetCoverLetterFileAsync(applicantId))
                .ReturnsAsync(serviceResult);
            _controller.ControllerContext = new ControllerContext()
            {
                HttpContext = new DefaultHttpContext()
            };
            var response = await _controller.ViewCoverLetter(applicantId);
            Assert.NotNull(response);
            var Result = Assert.IsType<FileContentResult>(response);
            Assert.Equal(dto.Content, Result.FileContents);
            Assert.Equal(dto.ContentType, Result.ContentType);

        }
        [Fact]
        public async Task DownloadCoverLetter_ReturnsNotFound_WhenFail()
        {
            int applicantId = 99;
            var dto = new FileResponseDto
            {
                Id = applicantId

            };

            var serviceResult = Result<FileResponseDto>.Fail("Fail");
            _coverLetterServiceMock
                .Setup(s => s.GetCoverLetterFileAsync(applicantId))
                .ReturnsAsync(serviceResult);
            var response = await _controller.ViewCoverLetter(applicantId);
            Assert.NotNull(response);
            var Result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Fail", apiResponse.Message);

        }
        [Fact]
        public async Task DownloadCoverLetter_ReturnsBadRequest_WhenException()
        {
            int applicantId = 5;

            _coverLetterServiceMock
                .Setup(s => s.GetCoverLetterFileAsync(applicantId))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.ViewCoverLetter(applicantId);
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);

        }


    }
}
