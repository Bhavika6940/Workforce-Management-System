using Castle.Core.Logging;
using JobPortal.API.Common;
using JobPortal.API.Controllers;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.DTOs.Role;
using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Domain.Entities.Applicants;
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
    public class ApplicantControllerTests
    {
        private readonly Mock<ILogger<ApplicantController>> _iloggerMock;
        private readonly Mock<IApplicantService> _applicantServiceMock;
        private readonly ApplicantController _controller;
        public ApplicantControllerTests()
        {
            _iloggerMock = new Mock<ILogger<ApplicantController>>();
            _applicantServiceMock = new Mock<IApplicantService>();   
            _controller = new ApplicantController(_iloggerMock.Object, _applicantServiceMock.Object);  

        }
        [Fact]
        public async Task GetAllApplicants_ReturnsOk_WithSuccess()
        {
            //Arrange
            int id = 1;
            var filterdto = new ApplicantFilterDto();
            string message = "Retrieved the records successfully.";
            var data = new PaginatedResponse<ApplicantListDto>
            (
                new List<ApplicantListDto> { new ApplicantListDto { Id = id } },
                totalCount: 1,
                pageNumber: 1,
                pageSize: 10
            );

            var serviceResult = Result<PaginatedResponse<ApplicantListDto>>.Success(data, message);

            _applicantServiceMock
                .Setup(s => s.GetAllApplicantsAsync(filterdto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetAllApplicants(filterdto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<ApplicantListDto>>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(data, apiResponse.Data);
            Assert.Single(apiResponse.Data.Data);
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task GetAllApplicants_ReturnsBadRequest_WithFail()
        {
            //Arrange

            var filterdto = new ApplicantFilterDto();
            string message = "Records are not found.";


            var serviceResult = Result<PaginatedResponse<ApplicantListDto>>.Fail(message);
           
            _applicantServiceMock
                .Setup(s => s.GetAllApplicantsAsync(filterdto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.GetAllApplicants(filterdto);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<ApplicantListDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task GetAllApplicants_ReturnsBadRequest_WithException()
        {
            //Arrange
            var filterdto = new ApplicantFilterDto();
            string message = "Unexpected error.";

            _applicantServiceMock
                .Setup(s => s.GetAllApplicantsAsync(filterdto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.GetAllApplicants(filterdto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<ApplicantListDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task GetApplicantById_ReturnsOk_WithSuccess()
        {
            //Arrange
            var applicantId = 1;
            string message = "Found the record successfully.";
            var dto= new ApplicantDto { Id = applicantId};

            var serviceResult = Result<ApplicantDto>.Success(dto, message);

            _applicantServiceMock
                .Setup(s => s.GetApplicantByIdAsync(applicantId))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetApplicantById(applicantId);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<ApplicantDto>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(dto, apiResponse.Data); 
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task GetApplicantById_ReturnsNotFound_WithFail()
        {
            //Arrange
            var applicantId = 99;
            var message = "Applicant profile not found.";
            var dto = new ApplicantDto { Id = applicantId };
            
            var serviceResult = Result<ApplicantDto>.Fail(message);
            
            _applicantServiceMock
                .Setup(s => s.GetApplicantByIdAsync(applicantId))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.GetApplicantById(applicantId);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<string>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task GetApplicantById_ReturnsBadRequest_WithException()
        {
            //Arrange
            var applicantId = 5;
            string message = "Unexpected error.";
                       
            _applicantServiceMock
                .Setup(s => s.GetApplicantByIdAsync(applicantId))
                .ThrowsAsync(new Exception (message));
            
            //Act
            var response = await _controller.GetApplicantById(applicantId);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<string>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task TrackApplicantProgress_ReturnsOk_WithSuccess()
        {
            //Arrange
            var applicantId = 1;
            var dto = new TrackApplicantDto {ApplicantId = applicantId };
            string message = "Found the record successfully.";

            var serviceResult = Result<TrackApplicantDto>.Success(dto, message);

            _applicantServiceMock
                .Setup(s => s.TrackApplicantProgressAsync(applicantId))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.TrackApplicantProgress(applicantId);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<TrackApplicantDto>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(dto, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task TrackApplicantProgress_ReturnsNotFound_WithFail()
        {
            //Arrange
            var applicantId = 1;
            string message = "Record not found.";

            var serviceResult = Result<TrackApplicantDto>.Fail(message);
            
            _applicantServiceMock
                .Setup(s => s.TrackApplicantProgressAsync(applicantId))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.TrackApplicantProgress(applicantId);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<TrackApplicantDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task TrackApplicantProgress_ReturnsBadRequest_WithException()
        {
            //Arrange
            var applicantId = 1;
            string message = "Unexpected error.";
            
            _applicantServiceMock
                .Setup(s => s.TrackApplicantProgressAsync(applicantId))
                .ThrowsAsync(new Exception(message));
            
            //Act
            var response = await _controller.TrackApplicantProgress(applicantId);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<TrackApplicantDto>>(result.Value);
            Assert.False(apiResponse.Success);

            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task LinkApplicant_ReturnsOk_WithSuccess()
        {
            //Arrange
            int applicantId = 1;
            int jobId = 2;
            string message = "Uploaded the record successfully.";
            var dto = new LinkApplicantDto { ApplicantId = applicantId ,JobId=jobId};
            
            var serviceResult = Result<int>.Success(dto.JobId, message);
            
            _applicantServiceMock
                .Setup(s => s.LinkApplicantAsync(dto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.LinkApplicant(dto);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(dto.JobId, apiResponse.Data);
            Assert.Equal( message, apiResponse.Message);


        }
        [Fact]
        public async Task LinkApplicant_ReturnsBadRequest_WithFail()
        {
            //Arrange
            int applicantId = 99;
            int jobId = 2;
            var dto = new LinkApplicantDto { ApplicantId = applicantId, JobId = jobId };
            string message = "Validation failed.";

            var serviceResult = Result<int>.Fail(message);

            _applicantServiceMock
                .Setup(s => s.LinkApplicantAsync(dto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.LinkApplicant(dto);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task LinkApplicant_ReturnsBadRequest_WithException()
        {
            //Arrange
            int applicantId = 99;
            int jobId = 2;
            var dto = new LinkApplicantDto { ApplicantId = applicantId, JobId = jobId };
            string message = "Unexpected error.";
            _applicantServiceMock
                .Setup(s => s.LinkApplicantAsync(dto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.LinkApplicant(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task AddApplicant_ReturnsOk_WithSuccess()
        {
            //Arrange
            int applicantId = 1;
            string firstName = "Alex";
            string message = "Uploaded the record successfully.";
            var dto = new CreateApplicantDto { FirstName = firstName };

            var serviceResult = Result<int>.Success(applicantId, message);
            _applicantServiceMock
                .Setup(s => s.AddApplicantAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.AddApplicant(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(applicantId, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task AddApplicant_ReturnsBadRequest_WithFail()
        {
            //Arrange
            string firstName = "Alex";
            string message = "Unable to upload the record.";
            var dto = new CreateApplicantDto { FirstName = firstName };

            var serviceResult = Result<int>.Fail(message);

            _applicantServiceMock
                .Setup(s => s.AddApplicantAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.AddApplicant(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task AddApplicant_ReturnsBadRequest_WithException()
        {
            //Arrange
            string firstName = "Alex";
            string message = "Unexpected error.";
            var dto = new CreateApplicantDto { FirstName = firstName };

            _applicantServiceMock
                .Setup(s => s.AddApplicantAsync(dto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.AddApplicant(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task UpdateApplicant_ReturnsOk_WithSuccess()
        {
            //Arrange
            int applicantId = 1;
            string firstName = "Alex";
            string message = "Updated the record successfully.";
            var dto = new UpdateApplicantDto { FirstName = firstName };

            var serviceResult = Result<int>.Success(applicantId, message);

            _applicantServiceMock
                .Setup(s => s.UpdateApplicantAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.UpdateApplicant(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(applicantId, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task UpdateApplicant_ReturnsNotFound_WithFail()
        {
            //Arrange
            string firstName = "Alex";
            string message = "Record cannot be found.";
            var dto = new UpdateApplicantDto { FirstName = firstName };

            var serviceResult = Result<int>.Fail(message);

            _applicantServiceMock
                .Setup(s => s.UpdateApplicantAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.UpdateApplicant(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<string>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task UpdateApplicant_ReturnsBadRequest_WithException()
        {
            //Arrange
            string firstName = "Alex";
            string message = "Unexpected error.";
            var dto = new UpdateApplicantDto { FirstName = firstName };

            _applicantServiceMock
                .Setup(s => s.UpdateApplicantAsync(dto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.UpdateApplicant(dto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task DeleteApplicant_ReturnsOk_WithSuccess()
        {
            //Arrange
            int applicantId = 1;
            string firstName = "Alex";
            string message = "Deleted the record successfully.";
            var dto = new ApplicantDto { Id = applicantId, FirstName = firstName };

            var serviceResult = Result<int>.Success(applicantId, message);

            _applicantServiceMock
                .Setup(s => s.DeleteApplicantAsync(applicantId))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.DeleteApplicant(applicantId);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(applicantId, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task DeleteApplicant_ReturnsNotFound_WithFail()
        {
            //Arrange
            int applicantId = 99;
            string firstName = "Alex";
            var dto = new ApplicantDto { Id = applicantId, FirstName = firstName };
            string message = "No record found.";
            
            var serviceResult = Result<int>.Fail(message);
            
            _applicantServiceMock
                .Setup(s => s.DeleteApplicantAsync(applicantId))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.DeleteApplicant(applicantId);
            
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task DeleteApplicant_ReturnsBadRequest_WithException()
        {
            //Arrange
            int applicantId = 5;
            string firstName = "Alex";
            var dto = new ApplicantDto { Id = applicantId, FirstName = firstName };
            string message = "Unexpected error.";
            
            _applicantServiceMock
                .Setup(s => s.DeleteApplicantAsync(applicantId))
                .ThrowsAsync(new Exception(message));
            
            //Act
            var response = await _controller.DeleteApplicant(applicantId);
           
            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);


        }
        
        

    }





}

