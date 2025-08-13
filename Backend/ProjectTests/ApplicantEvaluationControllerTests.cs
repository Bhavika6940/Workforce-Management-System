using JobPortal.API.Common;
using JobPortal.API.Controllers;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.ApplicantEvaluation;
using JobPortal.Application.Interfaces;
using JobPortal.Application.Interfaces.ApplicantEvaluations;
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
    public class ApplicantEvaluationControllerTests
    {
        private readonly Mock<ILogger<ApplicantEvaluationController>> _iloggerMock;
        private readonly Mock<IApplicantEvaluationService> _applicantEvaluationService;
        private readonly ApplicantEvaluationController _controller;
        public ApplicantEvaluationControllerTests()
        {
            _iloggerMock = new Mock<ILogger<ApplicantEvaluationController>>();
            _applicantEvaluationService = new Mock<IApplicantEvaluationService>();
            _controller = new ApplicantEvaluationController(_iloggerMock.Object, _applicantEvaluationService.Object);
        }
        [Fact]
        public async Task GetAllApplicantEvaluation_ReturnsOk_WhenSuccess()
        {
            //Arrange
            int id = 1;
            var applicantEvaluationFilterDto = new ApplicantEvaluationFilterDto();
            var data = new PaginatedResponse<ApplicantEvaluationDto>(
                new List<ApplicantEvaluationDto> { new ApplicantEvaluationDto { Id = id } },
                totalCount: 1,
                pageNumber: 1,
                pageSize: 10
            );

            var serviceResult = Result<PaginatedResponse<ApplicantEvaluationDto>>.Success(data);

            _applicantEvaluationService
                .Setup(s => s.GetAllApplicantEvaluationAsync(applicantEvaluationFilterDto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetAllApplicantEvaluation(applicantEvaluationFilterDto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<ApplicantEvaluationDto>>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Single(apiResponse.Data.Data);
        }

        [Fact]
        public async Task GetAllApplicantEvaluation_ReturnsNotFound_WithFail()
        {
            //Arrange
            var applicantEvaluationFilterDto = new ApplicantEvaluationFilterDto();
            string message = "No records are found.";

            var serviceResult = Result<PaginatedResponse<ApplicantEvaluationDto>>.Fail(message);

            _applicantEvaluationService
                .Setup(s => s.GetAllApplicantEvaluationAsync(applicantEvaluationFilterDto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetAllApplicantEvaluation(applicantEvaluationFilterDto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<ApplicantEvaluationDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task GetAllApplicantEvaluation_ReturnsBadRequest_WithException()
        {
            //Arrange
            var applicantEvaluationFilterDto = new ApplicantEvaluationFilterDto();
            string message = "Unexpected error.";

            _applicantEvaluationService
                .Setup(s => s.GetAllApplicantEvaluationAsync(applicantEvaluationFilterDto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.GetAllApplicantEvaluation(applicantEvaluationFilterDto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<ApplicantEvaluationDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task GetApplicantEvaluation_ReturnsOk_WithSuccess()
        {
            //Arrange
            int appId = 1;
            string message = "Applicant found.";
            var dto = new ApplicantEvaluationDto { Id = appId };

            var serviceResult = Result<ApplicantEvaluationDto>.Success(dto, message);

            _applicantEvaluationService
                .Setup(s => s.GetApplicantEvaluationAsync(appId))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetApplicantEvaluation(appId);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<ApplicantEvaluationDto>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            Assert.Equal(appId, apiResponse.Data.Id);
        }

        [Fact]
        public async Task GetApplicantEvaluation_ReturnsBadRequest_WithFail()
        {
            //Arrange
            int appId = 99;
            string message = "Applicant not found.";

            var serviceResult = Result<ApplicantEvaluationDto>.Fail(message);

            _applicantEvaluationService
                .Setup(s => s.GetApplicantEvaluationAsync(appId))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetApplicantEvaluation(appId);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<ApplicantEvaluationDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task GetApplicantEvaluation_ReturnsBadRequest_WithException()
        {
            //Arrange
            int appId = 5;
            string message = "Unexpected error.";

            _applicantEvaluationService
                .Setup(s => s.GetApplicantEvaluationAsync(appId))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.GetApplicantEvaluation(appId);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<ApplicantEvaluationDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task AssignHiringManager_ReturnsOk_WithSuccess()
        {
            //Arrange
            int applicantId = 2;
            string message = "Assigned Successfully.";
            var dto = new AssignHiringManagerDto { ApplicantId = applicantId };

            var serviceResult = Result<int>.Success(dto.ApplicantId, message);

            _applicantEvaluationService
                .Setup(s => s.AssignHiringManagerAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.AssignHiringManager(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            Assert.Equal(applicantId, apiResponse.Data);
        }

        [Fact]
        public async Task AssignHiringManager_ReturnsBadRequest_WithFail()
        {
            //Arrange
            int applicantId = 99;
            string message = "Record not found.";
            var dto = new AssignHiringManagerDto { ApplicantId = applicantId };

            var serviceResult = Result<int>.Fail(message);

            _applicantEvaluationService
                .Setup(s => s.AssignHiringManagerAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.AssignHiringManager(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task AssignHiringManager_ReturnsBadRequest_WithException()
        {
            //Arrange
            int applicantId = 5;
            string message = "Unexpected error.";
            var dto = new AssignHiringManagerDto { ApplicantId = applicantId };

            _applicantEvaluationService
                .Setup(s => s.AssignHiringManagerAsync(dto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.AssignHiringManager(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task UpdateApplicantEvaluation_ReturnsOk_WithSuccess()
        {
            //Arrange
            int id = 1;
            var dto = new UpdateApplicantEvaluationDto { Id = id };
            string message = "Updated Successfully.";

            var serviceResult = Result<int>.Success(dto.Id, message);

            _applicantEvaluationService
                .Setup(s => s.UpdateApplicantEvaluationAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.UpdateApplicantEvaluation(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(dto.Id, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task UpdateApplicantEvaluation_ReturnsBadRequest_WithFail()
        {
            //Arrange
            int id = 99;
            var dto = new UpdateApplicantEvaluationDto { Id = id };
            string message = "Record not found.";

            var serviceResult = Result<int>.Fail(message);

            _applicantEvaluationService
                .Setup(s => s.UpdateApplicantEvaluationAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.UpdateApplicantEvaluation(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task UpdateApplicantEvaluation_ReturnsBadRequest_WithException()
        {
            //Arrange
            int id = 99;
            var dto = new UpdateApplicantEvaluationDto { Id = id };
            string message = "Unexpected error.";

            _applicantEvaluationService
                .Setup(s => s.UpdateApplicantEvaluationAsync(dto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.UpdateApplicantEvaluation(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task DeleteApplicantEvaluation_ReturnsOk_WithSuccess()
        {
            //Arrange
            int applicantId = 3;
            string message = "Record deleted successfully.";
            var dto = new ApplicantEvaluationDto { Id = applicantId };

            var serviceResult = Result<int>.Success(dto.Id, message);

            _applicantEvaluationService
               .Setup(s => s.DeleteApplicantEvaluationAsync(applicantId))
               .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.DeleteApplicantEvaluation(applicantId);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(dto.Id, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task DeleteApplicantEvaluation_ReturnsBadRequest_WithFail()
        {
            //Arrange
            int applicantId = 99;
            string message = "No such record exist.";
            var dto = new ApplicantEvaluationDto { Id = applicantId };

            var serviceResult = Result<int>.Fail(message);

            _applicantEvaluationService
               .Setup(s => s.DeleteApplicantEvaluationAsync(applicantId))
               .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.DeleteApplicantEvaluation(applicantId);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task DeleteApplicantEvaluation_ReturnsBadRequest_WithException()
        {
            //Arrange
            int applicantId = 99;
            string message = "Unexpected error.";
            var dto = new ApplicantEvaluationDto { Id = applicantId };

            _applicantEvaluationService
               .Setup(s => s.DeleteApplicantEvaluationAsync(applicantId))
               .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.DeleteApplicantEvaluation(applicantId);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }


    }
}
