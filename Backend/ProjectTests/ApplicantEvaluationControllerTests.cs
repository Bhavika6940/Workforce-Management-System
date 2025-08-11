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
            var applicantEvaluationFilterDto = new ApplicantEvaluationFilterDto();
            var Data = new PaginatedResponse<ApplicantEvaluationDto>(
                new List<ApplicantEvaluationDto> { new ApplicantEvaluationDto { Id = 1 } },
                totalCount: 1,
                pageNumber: 1,
                pageSize: 10
                );
            var serviceResult = Result<PaginatedResponse<ApplicantEvaluationDto>>.Success(Data);
            _applicantEvaluationService
                .Setup(s => s.GetAllApplicantEvaluationAsync(applicantEvaluationFilterDto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.GetAllApplicantEvaluation(applicantEvaluationFilterDto);
            Assert.NotNull(response);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<ApplicantEvaluationDto>>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Single(apiResponse.Data.Data);
        }
        [Fact]
        public async Task GetAllApplicantEvaluation_ReturnsNotFound_WithFail()
        {
            var applicantEvaluationFilterDto = new ApplicantEvaluationFilterDto();
            var serviceResult = Result<PaginatedResponse<ApplicantEvaluationDto>>.Fail("No records are found");
            _applicantEvaluationService
                .Setup(s => s.GetAllApplicantEvaluationAsync(applicantEvaluationFilterDto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.GetAllApplicantEvaluation(applicantEvaluationFilterDto);
            Assert.NotNull(response);
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<ApplicantEvaluationDto>>>(badRequestResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("No records are found", apiResponse.Message);

        }
        [Fact]
        public async Task GetAllApplicantEvaluation_ReturnsBadRequest_WithException()
        {
            var applicantEvaluationFilterDto = new ApplicantEvaluationFilterDto();

            _applicantEvaluationService
                .Setup(s => s.GetAllApplicantEvaluationAsync(applicantEvaluationFilterDto))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.GetAllApplicantEvaluation(applicantEvaluationFilterDto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<ApplicantEvaluationDto>>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);

        }
        [Fact]
        public async Task GetApplicantEvaluation_ReturnsOk_WithSuccess()
        {
            int appId = 1;
            var dto = new ApplicantEvaluationDto { Id = appId };
            var serviceResult = Result<ApplicantEvaluationDto>.Success(dto, "Applicant found");
            _applicantEvaluationService
                .Setup(s => s.GetApplicantEvaluationAsync(appId))
                .ReturnsAsync(serviceResult);
            var response = await _controller.GetApplicantEvaluation(appId);
            Assert.NotNull(response);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<ApplicantEvaluationDto>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal("Applicant found", apiResponse.Message);
            Assert.Equal(appId, apiResponse.Data.Id);
        }
        [Fact]
        public async Task GetApplicantEvaluation_ReturnsBadRequest_WithFail()
        {
            int appId = 99;

            var serviceResult = Result<ApplicantEvaluationDto>.Fail("Applicant not found");
            _applicantEvaluationService
                .Setup(s => s.GetApplicantEvaluationAsync(appId))
                .ReturnsAsync(serviceResult);
            var response = await _controller.GetApplicantEvaluation(appId);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<ApplicantEvaluationDto>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Applicant not found", apiResponse.Message);
        }
        [Fact]
        public async Task GetApplicantEvaluation_ReturnsBadRequest_WithException()
        {
            int appId = 5;
            _applicantEvaluationService
                .Setup(s => s.GetApplicantEvaluationAsync(appId))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.GetApplicantEvaluation(appId);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<ApplicantEvaluationDto>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);
        }
        [Fact]
        public async Task AssignHiringManager_ReturnsOk_WithSuccess()
        {
            int applicantId = 2;
            var dto = new AssignHiringManagerDto { ApplicantId = applicantId };
            var serviceResult = Result<int>.Success(dto.ApplicantId, "Assigned Successfully");
            _applicantEvaluationService
                .Setup(s => s.AssignHiringManagerAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.AssignHiringManager(dto);
            Assert.NotNull(response);
            var OkResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(OkResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal("Assigned Successfully", apiResponse.Message);
            Assert.Equal(applicantId, apiResponse.Data);

        }
        [Fact]
        public async Task AssignHiringManager_ReturnsBadRequest_WithFail()
        {
            int applicantId = 99;
            var dto = new AssignHiringManagerDto { ApplicantId = applicantId };
            var serviceResult = Result<int>.Fail("Record not found");
            _applicantEvaluationService
                .Setup(s => s.AssignHiringManagerAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.AssignHiringManager(dto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Record not found", apiResponse.Message);


        }
        [Fact]
        public async Task AssignHiringManager_ReturnsBadRequest_WithException()
        {
            int applicantId = 5;
            var dto = new AssignHiringManagerDto { ApplicantId = applicantId };

            _applicantEvaluationService
                .Setup(s => s.AssignHiringManagerAsync(dto))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.AssignHiringManager(dto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);


        }
        [Fact]
        public async Task UpdateApplicantEvaluation_ReturnsOk_WithSuccess()
        {
            var dto = new UpdateApplicantEvaluationDto { Id = 1, HiringManagerId = 4, ApplicantId = 3 };
            var serviceResult = Result<int>.Success(dto.Id, "Updated Successfully");
            _applicantEvaluationService
                .Setup(s => s.UpdateApplicantEvaluationAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.UpdateApplicantEvaluation(dto);
            Assert.NotNull(response);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(dto.Id, apiResponse.Data);
            Assert.Equal("Updated Successfully", apiResponse.Message);


        }
        [Fact]
        public async Task UpdateApplicantEvaluation_ReturnsBadRequest_WithFail()
        {
            var dto = new UpdateApplicantEvaluationDto { Id = 99, HiringManagerId = 4, ApplicantId = 3 };
            var serviceResult = Result<int>.Fail("Record not found");
            _applicantEvaluationService
                .Setup(s => s.UpdateApplicantEvaluationAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.UpdateApplicantEvaluation(dto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);

            Assert.Equal("Record not found", apiResponse.Message);


        }
        [Fact]
        public async Task UpdateApplicantEvaluation_ReturnsBadRequest_WithException()
        {
            var dto = new UpdateApplicantEvaluationDto { Id = 99, HiringManagerId = 4, ApplicantId = 3 };

            _applicantEvaluationService
                .Setup(s => s.UpdateApplicantEvaluationAsync(dto))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.UpdateApplicantEvaluation(dto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);

            Assert.Equal("Unexpected error", apiResponse.Message);


        }
        [Fact]
        public async Task DeleteApplicantEvaluation_ReturnsOk_WithSuccess()
        {
            int applicantId = 3;
            var dto = new ApplicantEvaluationDto { Id = applicantId };
            var serviceResult = Result<int>.Success(dto.Id, "Record deleted successfully");
            _applicantEvaluationService
               .Setup(s => s.DeleteApplicantEvaluationAsync(applicantId))
               .ReturnsAsync(serviceResult);
            var response = await _controller.DeleteApplicantEvaluation(applicantId);
            Assert.NotNull(response);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(dto.Id, apiResponse.Data);
            Assert.Equal("Record deleted successfully", apiResponse.Message);

        }
        [Fact]
        public async Task DeleteApplicantEvaluation_ReturnsBadRequest_WithFail()
        {
            int applicantId = 99;
            var dto = new ApplicantEvaluationDto { Id = applicantId };
            var serviceResult = Result<int>.Fail("No such record exist");
            _applicantEvaluationService
               .Setup(s => s.DeleteApplicantEvaluationAsync(applicantId))
               .ReturnsAsync(serviceResult);
            var response = await _controller.DeleteApplicantEvaluation(applicantId);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            
            Assert.Equal("No such record exist", apiResponse.Message);

        }
        [Fact]
        public async Task DeleteApplicantEvaluation_ReturnsBadRequest_WithException()
        {
            int applicantId = 99;
            var dto = new ApplicantEvaluationDto { Id = applicantId };

            _applicantEvaluationService
               .Setup(s => s.DeleteApplicantEvaluationAsync(applicantId))
               .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.DeleteApplicantEvaluation(applicantId);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);

            Assert.Equal("Unexpected error", apiResponse.Message);

        }

    }
}
