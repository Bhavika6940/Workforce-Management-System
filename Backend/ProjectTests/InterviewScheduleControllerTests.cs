using Castle.Core.Logging;
using JobPortal.API.Common;
using JobPortal.API.Controllers;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Interview;
using JobPortal.Application.DTOs.InterviewSchedule;
using JobPortal.Application.Interfaces.InterviewSchedules;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestPlatform.Common;
using Moq;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ProjectTests
{
    public class InterviewScheduleControllerTests
    {
        private readonly Mock<ILogger<InterviewScheduleController>> _iloggerMock;
        private readonly Mock<IInterviewScheduleService> _interviewServiceMock;
        private readonly InterviewScheduleController _controller;
        public InterviewScheduleControllerTests()
        {
            _iloggerMock= new Mock<ILogger<InterviewScheduleController>>();
            _interviewServiceMock= new Mock<IInterviewScheduleService>();
            _controller = new InterviewScheduleController(_iloggerMock.Object, _interviewServiceMock.Object);
        }
        [Fact]
        public async Task GetInterviewSchedules_ReturnsOk_WhenSuccess()
        {
            int jobid = 3;
            int applicantId = 2;
            int interviewId = 10;

            var requestdto=new RequestInterviewScheduleDto { ApplicantId = applicantId, JobId = jobid };
            var scheduledto = new InterviewScheduleDto { Id = interviewId };
            var serviceResult = Result<InterviewScheduleDto>.Success(scheduledto, "Found");
            _interviewServiceMock
                .Setup(s=>s.GetByApplicantAndJobAsync(requestdto))
                .ReturnsAsync(serviceResult);
            var response= await _controller.GetInterviewSchedules(requestdto);
            Assert.NotNull(response);
            var Result=Assert.IsType<OkObjectResult>(response);
            var apiResponse=Assert.IsType<ApiResponse<InterviewScheduleDto>>(Result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal("Found", apiResponse.Message);
            Assert.Equal(interviewId, scheduledto.Id);


        }
        [Fact]
        public async Task GetInterviewSchedules_ReturnsNotFound_WhenSuccess()
        {
            int jobid = 99;
            int applicantId = 52;

            var requestdto = new RequestInterviewScheduleDto { ApplicantId = applicantId, JobId = jobid };
            
            var serviceResult = Result<InterviewScheduleDto>.Fail("Not Found");
            _interviewServiceMock
                .Setup(s => s.GetByApplicantAndJobAsync(requestdto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.GetInterviewSchedules(requestdto);
            Assert.NotNull(response);
            var Result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<InterviewScheduleDto>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Not Found", apiResponse.Message);
           


        }
        [Fact]
        public async Task GetInterviewSchedules_ReturnsBadRequest_WhenSuccess()
        {
            int jobid = 92;
            int applicantId = 50;

            var requestdto = new RequestInterviewScheduleDto { ApplicantId = applicantId, JobId = jobid };
            _interviewServiceMock
                .Setup(s => s.GetByApplicantAndJobAsync(requestdto))
                .ThrowsAsync(new Exception ("Unexpected error"));
            var response = await _controller.GetInterviewSchedules(requestdto);
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<InterviewScheduleDto>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);



        }
        [Fact]
        public async Task ScheduleInterview_ReturnsOk_WhenSuccess()
        {
            int jobid = 3;
            int applicantId = 2;
            var dto=new CreateInterviewScheduleDto { ApplicantId=applicantId, JobId=jobid };
            var serviceResult = Result<int>.Success(101, "Interview scheduled");
            _interviewServiceMock
                .Setup(s => s.AddInterviewScheduleAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.ScheduleInterview(dto);
            Assert.NotNull(response);
            var Result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal("Interview scheduled", apiResponse.Message);
            Assert.Equal(101, apiResponse.Data);

        }
        [Fact]
        public async Task ScheduleInterview_ReturnsBadRequest_WhenFail()
        {
            int jobid = 99;
            int applicantId = 25;
            var dto = new CreateInterviewScheduleDto { ApplicantId = applicantId, JobId = jobid };
            var serviceResult = Result<int>.Fail("Not Found");
            _interviewServiceMock
                .Setup(s => s.AddInterviewScheduleAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.ScheduleInterview(dto);
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Not Found", apiResponse.Message);
            

        }
        [Fact]
        public async Task ScheduleInterview_ReturnsBadRequest_WhenException()
        {
            int jobid = 99;
            int applicantId = 25;
            var dto = new CreateInterviewScheduleDto { ApplicantId = applicantId, JobId = jobid };
            
            _interviewServiceMock
                .Setup(s => s.AddInterviewScheduleAsync(dto))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.ScheduleInterview(dto);
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);


        }
    }
}
