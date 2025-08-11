using Moq;
using JobPortal.Application.Interfaces.Jobs;
using Castle.Core.Logging;
using JobPortal.API.Controllers;
using Microsoft.Extensions.Logging;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Common;
using Microsoft.AspNetCore.Mvc;
using JobPortal.API.Common;
using System.Reflection;
using JobPortal.Application.DTOs;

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
            var filterDto = new JobFilterDto();
            var responseData = new PaginatedResponse<JobListDto>(
                new List<JobListDto> { new JobListDto { Title = "Developer" } },
                totalCount: 1,
                pageNumber: 1,
                pageSize: 10
                );

            var serviceResult = Result<PaginatedResponse<JobListDto>>.Success(responseData);
            _jobServiceMock
                .Setup(s => s.GetAllFilterJobOpeningAsync(filterDto))
                .ReturnsAsync(serviceResult);
            var response=await _controller.GetAllFilterJobOpening(filterDto);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiresponse = Assert.IsType<ApiResponse<PaginatedResponse<JobListDto>>>(okResult.Value);
            Assert.True(apiresponse.Success);
            Assert.Single(apiresponse.Data.Data);

        }
        [Fact]
        public async Task GetAllFilterJobOpening_ReturnsNotFound_WhenServiceFails()
        {
            
            var filterDto = new JobFilterDto();
            var serviceResult = Result<PaginatedResponse<JobListDto>>.Fail("No jobs found");
            _jobServiceMock
                .Setup(s => s.GetAllFilterJobOpeningAsync(filterDto))
                .ReturnsAsync(serviceResult);

           
            var result = await _controller.GetAllFilterJobOpening(filterDto);
            
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            var response = Assert.IsType<ApiResponse<PaginatedResponse<JobListDto>>>(notFoundResult.Value);
            Assert.False(response.Success);
            Assert.Equal("No jobs found", response.Message);

        }
        [Fact]
        public async Task GetAllFilterJobOpening_ReturnsBadRquest_WhenExceptionThrown()
        {
          
            var filterDto = new JobFilterDto();
            _jobServiceMock
                .Setup(s => s.GetAllFilterJobOpeningAsync(filterDto))
                .ThrowsAsync(new Exception("Unexpected error"));
            
            var result = await _controller.GetAllFilterJobOpening(filterDto);

            
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var response = Assert.IsType<ApiResponse<PaginatedResponse<JobListDto>>>(badRequestResult.Value);
            Assert.False(response.Success);
            Assert.Equal("Unexpected error", response.Message);

        }
        [Fact]
        public async Task GetJobById_ReturnsOk_WhenJobExists()
        {
            
            int jobId = 2;
            var jobDto = new JobDto { Id = jobId, Title = "Developer" };
            var result = Result<JobDto>.Success(jobDto, "Job found");

            _jobServiceMock
                .Setup(s => s.GetJobByIdAsync(jobId))
                .ReturnsAsync(result);
            
            var actionResult = await _controller.GetJobById(jobId);

            
            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var response = Assert.IsType<ApiResponse<JobDto>>(okResult.Value);
            Assert.True(response.Success);
            Assert.Equal("Developer", response.Data.Title);
        }
        [Fact]
        public async Task GetJobById_ReturnsNotFound_WhenJobNotFound()
        {
           
            int jobId = 99;
            var result = Result<JobDto>.Fail("Job not found");

            _jobServiceMock
                .Setup(s => s.GetJobByIdAsync(jobId))
                .ReturnsAsync(result);

          
            var actionResult = await _controller.GetJobById(jobId);

            
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(actionResult);
            var response = Assert.IsType<ApiResponse<JobDto>>(notFoundResult.Value);
            Assert.False(response.Success);
            Assert.Equal("Job not found", response.Message);
        }
        [Fact]
        public async Task GetJobById_ReturnsBadRequest_WhenExceptionThrown()
        {
           
            int jobId = 5;
            _jobServiceMock
                .Setup(s => s.GetJobByIdAsync(jobId))
                .Throws(new Exception("Unexpected error"));

            
            var actionResult = await _controller.GetJobById(jobId);

            
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult);
            var response = Assert.IsType<ApiResponse<JobDto>>(badRequestResult.Value);
            Assert.False(response.Success);
            Assert.Equal("Unexpected error", response.Message);
        }
        [Fact]
        public async Task AddJobs_ReturnsOk_WhenJobIsAddedSuccessfully()
        {
            
            var createJobDto = new CreateJobDto { Title = "Developer" };
            var result = Result<int>.Success(101, "Job added successfully");
            _jobServiceMock
                .Setup(s => s.AddJobAsync(createJobDto))
                .ReturnsAsync(result);
            
            var actionResult = await _controller.AddJobs(createJobDto);
           
            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            var response = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(response.Success);
            Assert.Equal(101, response.Data);
            Assert.Equal("Job added successfully", response.Message);
        }
        [Fact]
        public async Task AddJobs_ReturnsBadRequest_WhenServiceFails()
        {
            
            var createJobDto = new CreateJobDto { Title = "Tester" };
            var result = Result<int>.Fail("Validation failed");

            _jobServiceMock
                .Setup(s => s.AddJobAsync(createJobDto))
                .ReturnsAsync(result);

            
            var actionResult = await _controller.AddJobs(createJobDto);
            
            var badRequest = Assert.IsType<BadRequestObjectResult>(actionResult);
            var response = Assert.IsType<ApiResponse<int>>(badRequest.Value);
            Assert.False(response.Success);
            Assert.Equal("Validation failed", response.Message);


        }
        [Fact]
        public async Task AddJobs_ReturnsBadRequest_WhenExceptionThrown()
        {
            
            var createJobDto = new CreateJobDto { Title = "Support Engineer" };
            _jobServiceMock
                .Setup(s => s.AddJobAsync(createJobDto))
                .ThrowsAsync(new Exception("Unexpected error"));

            
            var actionResult = await _controller.AddJobs(createJobDto);

            
            var badRequest = Assert.IsType<BadRequestObjectResult>(actionResult);
            var response = Assert.IsType<ApiResponse<int>>(badRequest.Value);
            Assert.False(response.Success);
            Assert.Equal("Unexpected error", response.Message);
        }
        [Fact]
        public async Task UpdateJobs_ReturnsOk_WhenUpdateIsSuccessful()
        {
            
            var updateJobDto = new UpdateJobDto { Id = 1, Title = "Updated Title" };
            var result = Result<int>.Success(1, "Update successful");
            _jobServiceMock
                .Setup(s => s.UpdateJobAsync(updateJobDto))
                .ReturnsAsync(result);

            
            var response = await _controller.UpdateJobs(updateJobDto);
            
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(1, apiResponse.Data);
            Assert.Equal("Update successful", apiResponse.Message);
        }
        [Fact]
        public async Task UpdateJobs_ReturnsNotFound_WhenUpdateFails()
        {
            
            var updateJobDto = new UpdateJobDto { Id = 99, Title = "Non-Existent Job" };
            var result = Result<int>.Fail("Job not found");
            _jobServiceMock
                .Setup(s => s.UpdateJobAsync(updateJobDto))
                .ReturnsAsync(result);
            
            var response = await _controller.UpdateJobs(updateJobDto);
            
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(notFoundResult.Value);
            Assert.Equal("Job not found", apiResponse.Message);
        }
        [Fact]
        public async Task UpdateJobs_ReturnsBadRequest_WhenExceptionIsThrown()
        {
            
            var updateJobDto = new UpdateJobDto { Id = 1, Title = "Crash test" };
            _jobServiceMock
                .Setup(s => s.UpdateJobAsync(updateJobDto))
                .ThrowsAsync(new Exception("Unexpected error"));
            
            var response = await _controller.UpdateJobs(updateJobDto);

            
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badRequestResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);
        }
        [Fact]
        public async Task DeleteJobs_ReturnsOk_WhenDeletionSucceeds()
        {
            
            int jobId = 1;
            var result = Result<int>.Success(jobId, "Job deleted successfully");
            _jobServiceMock
                .Setup(s => s.DeleteJobAsync(jobId))
                .ReturnsAsync(result);
            
            var response = await _controller.DeleteJobs(jobId);
            
            var okResult = Assert.IsType<OkObjectResult>(response);
            var resp = okResult.Value;
            var apiResponse = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal("Job deleted successfully", apiResponse.Message);
            Assert.Equal(jobId, apiResponse.Data);

        }
        [Fact]
        public async Task DeleteJobs_ReturnsNotFound_WhenJobDoesNotExist()
        {
            
            int jobId = 99;
            var serviceResult = Result<int>.Fail("No record found");
            _jobServiceMock
                .Setup(s => s.DeleteJobAsync(jobId))
                .ReturnsAsync(serviceResult);

            
            var response = await _controller.DeleteJobs(jobId);
            
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(notFoundResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("No record found", apiResponse.Message);
        }
        [Fact]
        public async Task DeleteJobs_ReturnsBadRequest_WhenExceptionIsThrown()
        {
            
            int jobId = 6;
            _jobServiceMock
                .Setup(s => s.DeleteJobAsync(jobId))
                .ThrowsAsync(new Exception("Unexpected error"));
            
            var response = await _controller.DeleteJobs(jobId);

            
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiresponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.Equal("Unexpected error", apiresponse.Message);
        }
        [Fact]
        public async Task SetJobStatusAsync_ReturnsOk_WhenSuccess()
        {
            
            var dto = new SetJobStatusDto { Id = 1 };
            var serviceResult = Result<int>.Success(dto.Id, "Status Updated");
            _jobServiceMock
                .Setup(s => s.SetJobStatusAsync(dto))
                .ReturnsAsync(serviceResult);
            
            var response = await _controller.SetJobStatus(dto);
            
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal("Status Updated", apiResponse.Message);

        }
        [Fact]
        public async Task SetJobStatus_ReturnsNotFound_WhenFail()
        {
            
            var dto = new SetJobStatusDto{ Id = 99};
            var serviceResult = Result<int>.Fail("Not Found");
            _jobServiceMock
                .Setup(s => s.SetJobStatusAsync(dto))
                .ReturnsAsync(serviceResult);

            
            var response = await _controller.SetJobStatus(dto);
            
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(notFoundResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Not Found", apiResponse.Message);
        }
        [Fact]
        public async Task SetJobStatus_ReturnsBadRequest_OnException()
        {
            
            var dto = new SetJobStatusDto { Id = 5 };
            _jobServiceMock
                .Setup(s => s.SetJobStatusAsync(dto))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response= await _controller.SetJobStatus(dto);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiresponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiresponse.Success);
            Assert.Equal("Unexpected error", apiresponse.Message);

            
        }

    }
}