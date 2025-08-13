using Castle.Core.Logging;
using JobPortal.API.Common;
using JobPortal.API.Controllers;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces.Jobs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Moq;
using System.Reflection;

namespace ProjectTests
{
    public class JobControllerTests
    {
        private readonly Mock<IJobService> _jobServiceMock;
        private readonly Mock<ILogger<JobController>> _loggerMock;
        private readonly JobController _controller;

        public JobControllerTests()
        {
            _jobServiceMock = new Mock<IJobService>();
            _loggerMock = new Mock<ILogger<JobController>>();
            _controller = new JobController(_loggerMock.Object, _jobServiceMock.Object);
        }
        [Fact]
        public async Task getAllFilterJobOpening_ReturnsOk_WhenServiceReturnSuccess()
        {
            //Arrange
            string title = "Developer";
            var filterDto = new JobFilterDto();
            var responseData = new PaginatedResponse<JobListDto>(
                new List<JobListDto> { new JobListDto { Title = title } },
                totalCount: 1,
                pageNumber: 1,
                pageSize: 10
                );

            var serviceResult = Result<PaginatedResponse<JobListDto>>.Success(responseData);
            
            _jobServiceMock
                .Setup(s => s.GetAllFilterJobOpeningAsync(filterDto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response=await _controller.GetAllFilterJobOpening(filterDto);

            //Assert
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<JobListDto>>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Single(apiResponse.Data.Data);

        }
        [Fact]
        public async Task GetAllFilterJobOpening_ReturnsNotFound_WhenServiceFails()
        {
            //Arrange
            var filterDto = new JobFilterDto();
            string message = "No jobs found";

            var serviceResult = Result<PaginatedResponse<JobListDto>>.Fail(message);

            _jobServiceMock
                .Setup(s => s.GetAllFilterJobOpeningAsync(filterDto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetAllFilterJobOpening(filterDto);

            //Assert
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<JobListDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task GetAllFilterJobOpening_ReturnsBadRquest_WhenExceptionThrown()
        {
            //Arrange
            var filterDto = new JobFilterDto();
            string message = "Unexpected error";

            _jobServiceMock
                .Setup(s => s.GetAllFilterJobOpeningAsync(filterDto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.GetAllFilterJobOpening(filterDto);

            //Assert
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<JobListDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task GetJobById_ReturnsOk_WhenJobExists()
        {
            //Arrange
            int jobId = 2;
            string message = "Job found";
            var jobDto = new JobDto { Id = jobId, Title = "Developer" };

            var serviceResult = Result<JobDto>.Success(jobDto,message);

            _jobServiceMock
                .Setup(s => s.GetJobByIdAsync(jobId))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetJobById(jobId);

            //Assert
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<JobDto>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal("Developer", apiResponse.Data.Title);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task GetJobById_ReturnsNotFound_WhenJobNotFound()
        {
            //Arrange
            int jobId = 99;
            string message = "Job not found";

            var serviceResult = Result<JobDto>.Fail(message);

            _jobServiceMock
                .Setup(s => s.GetJobByIdAsync(jobId))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetJobById(jobId);

            //Assert
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<JobDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task GetJobById_ReturnsBadRequest_WhenExceptionThrown()
        {
            //Arrange
            int jobId = 5;
            string message = "Unexpected error";
            _jobServiceMock
                .Setup(s => s.GetJobByIdAsync(jobId))
                .Throws(new Exception(message));

            //Act
            var response = await _controller.GetJobById(jobId);

            //Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<JobDto>>(badRequestResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task AddJobs_ReturnsOk_WhenJobIsAddedSuccessfully()
        {
            //Arrange
            string title = "Developer";
            string message = "Job added successfully";
            var createJobDto = new CreateJobDto { Title = title };
   
            var serviceResult = Result<int>.Success(101, message);

            _jobServiceMock
                .Setup(s => s.AddJobAsync(createJobDto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.AddJobs(createJobDto);

            //Assert
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(101, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task AddJobs_ReturnsBadRequest_WhenServiceFails()
        {
            //Arrange
            string title = "Tester";
            string message = "Validation failed";
            var createJobDto = new CreateJobDto { Title = title };
            var serviceResult = Result<int>.Fail(message);

            _jobServiceMock
                .Setup(s => s.AddJobAsync(createJobDto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.AddJobs(createJobDto);

            //Assert
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task AddJobs_ReturnsBadRequest_WhenExceptionThrown()
        {
            //Arrange
            var createJobDto = new CreateJobDto { Title = "Support Engineer" };
            string message = "Unexpected error";

            _jobServiceMock
                .Setup(s => s.AddJobAsync(createJobDto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.AddJobs(createJobDto);

            //Assert
            var result=Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task UpdateJobs_ReturnsOk_WhenUpdateIsSuccessful()
        {
            //Arrange
            int id = 1;
            string title = "Updated Title";
            string message = "Update successful";
            var updateJobDto = new UpdateJobDto { Id = id, Title = title };
            
            var serviceResult = Result<int>.Success(id, message);
            
            _jobServiceMock
                .Setup(s => s.UpdateJobAsync(updateJobDto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.UpdateJobs(updateJobDto);

            //Assert
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(1, apiResponse.Data);
            Assert.Equal(message, apiResponse.Message);
        }

        [Fact]
        public async Task UpdateJobs_ReturnsNotFound_WhenUpdateFails()
        {
            //Arrange
            int id = 99;
            string title = "Non-Existent Job";
            string message = "Job not found";
            var updateJobDto = new UpdateJobDto { Id = id, Title = title };
            
            var serviceResult = Result<int>.Fail(message);
            
            _jobServiceMock
                .Setup(s => s.UpdateJobAsync(updateJobDto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.UpdateJobs(updateJobDto);

            //Assert
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task UpdateJobs_ReturnsBadRequest_WhenExceptionIsThrown()
        {
            //Arrange
            int id = 1;
            string title = "Crash test";
            string message = "Unexpected error";
            var updateJobDto = new UpdateJobDto { Id = id, Title = title };
            
            _jobServiceMock
                .Setup(s => s.UpdateJobAsync(updateJobDto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.UpdateJobs(updateJobDto);

            //Assert
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task DeleteJobs_ReturnsOk_WhenDeletionSucceeds()
        {
            //Arrange
            int jobId = 1;
            string message = "Job deleted successfully";
            
            var serviceResult = Result<int>.Success(jobId, message);
            
            _jobServiceMock
                .Setup(s => s.DeleteJobAsync(jobId))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.DeleteJobs(jobId);


            //Assert
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            Assert.Equal(jobId, apiResponse.Data);

        }
        [Fact]
        public async Task DeleteJobs_ReturnsNotFound_WhenJobDoesNotExist()
        {
            //Arrange
            int jobId = 99;
            string message = "No record found";

            var serviceResult = Result<int>.Fail(message);
            
            _jobServiceMock
                .Setup(s => s.DeleteJobAsync(jobId))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.DeleteJobs(jobId);

            //Assert
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task DeleteJobs_ReturnsBadRequest_WhenExceptionIsThrown()
        {
            //Arrange
            int jobId = 6;
            string message = "Unexpected error";
            
            _jobServiceMock
                .Setup(s => s.DeleteJobAsync(jobId))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.DeleteJobs(jobId);

            //Assert
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiresponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.Equal(message, apiresponse.Message);
        }
        [Fact]
        public async Task SetJobStatusAsync_ReturnsOk_WhenSuccess()
        {
            //Arrange
            int id = 1;
            string message = "Status Updated.";
            var dto = new SetJobStatusDto { Id = id };
            var serviceResult = Result<int>.Success(dto.Id, message);
            _jobServiceMock
                .Setup(s => s.SetJobStatusAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.SetJobStatus(dto);

            //Assert
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);

        }
        [Fact]
        public async Task SetJobStatus_ReturnsNotFound_WhenFail()
        {
            //Arrange
            int id = 99;
            string message = "Record not Found.";
            var dto = new SetJobStatusDto{ Id = id};
            
            var serviceResult = Result<int>.Fail(message);
            
            _jobServiceMock
                .Setup(s => s.SetJobStatusAsync(dto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.SetJobStatus(dto);

            //Assert
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }
        [Fact]
        public async Task SetJobStatus_ReturnsBadRequest_OnException()
        {
            //Arrange
            int id = 5;
            string message = "Unexpected error.";
            var dto = new SetJobStatusDto { Id = id };
            
            _jobServiceMock
                .Setup(s => s.SetJobStatusAsync(dto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.SetJobStatus(dto);
            
            //Assert
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiresponse = Assert.IsType<ApiResponse<int>>(result.Value);
            Assert.False(apiresponse.Success);
            Assert.Equal(message, apiresponse.Message);

            
        }

    }
}