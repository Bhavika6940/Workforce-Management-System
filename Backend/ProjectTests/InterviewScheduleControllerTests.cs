using Castle.Core.Logging;
using DocumentFormat.OpenXml.Wordprocessing;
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
        public async Task GetAllInterviewSchedule_ReturnsOk_WithSuccess()
        {
            //Arrange
            int id = 3;
            string applicantName = "applicant-user";
            string message = "Retrieved the records successfully.";

            var responseData = new PaginatedResponse<InterviewListDto>
            (
                new List<InterviewListDto> { new InterviewListDto { Id = id, ApplicantName = applicantName } },
                totalCount: 1,
                pageNumber: 1,
                pageSize: 10
            );
            var filterdto = new InterviewFilterDto();
            
            var serviceResult = Result<PaginatedResponse<InterviewListDto>>.Success(responseData, message);

            _interviewServiceMock
                .Setup(s => s.GetInterviewScheduleAndRoundAsync(filterdto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetAllInterviewSchedule(filterdto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<InterviewListDto>>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            Assert.Equal(responseData, apiResponse.Data);
            Assert.Single(apiResponse.Data.Data);
        }


        [Fact]
        public async Task GetAllInterviewSchedule_ReturnsBadRequest_WithFail()
        {
            //Arrange
            var filterdto = new InterviewFilterDto();
            string message = "No records are successfully.";
            
            var serviceResult = Result<PaginatedResponse<InterviewListDto>>.Fail(message);

            _interviewServiceMock
                .Setup(s => s.GetInterviewScheduleAndRoundAsync(filterdto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetAllInterviewSchedule(filterdto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<InterviewListDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }


        [Fact]
        public async Task GetAllInterviewSchedule_ReturnsBadRequest_WithException()
        {
            //Arrange
            var filterdto = new InterviewFilterDto();
            string message = "Unexpected error.";

            _interviewServiceMock
                .Setup(s => s.GetInterviewScheduleAndRoundAsync(filterdto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.GetAllInterviewSchedule(filterdto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<InterviewListDto>>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }


        [Fact]
        public async Task GetInterviewSchedules_ReturnsOk_WhenSuccess()
        {
            //Arrange
            int jobId = 3;
            int applicantId = 2;
            int interviewId = 10;
            string message = "Record Found.";
            var requestdto = new RequestInterviewScheduleDto { ApplicantId = applicantId, JobId = jobId };
            var scheduledto = new InterviewScheduleDto { Id = interviewId };
            
            var serviceResult = Result<InterviewScheduleDto>.Success(scheduledto, message);

            _interviewServiceMock
                .Setup(s => s.GetByApplicantAndJobAsync(requestdto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetInterviewSchedules(requestdto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<InterviewScheduleDto>>(result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            Assert.Equal(interviewId, apiResponse.Data.Id);
        }


        [Fact]
        public async Task GetInterviewSchedules_ReturnsNotFound_WhenFail()
        {
            //Arrange
            int jobId = 99;
            int applicantId = 52;
            string message = "Record not Found.";
            var requestdto = new RequestInterviewScheduleDto { ApplicantId = applicantId, JobId = jobId };

            var serviceResult = Result<InterviewScheduleDto>.Fail(message);

            _interviewServiceMock
                .Setup(s => s.GetByApplicantAndJobAsync(requestdto))
                .ReturnsAsync(serviceResult);

            //Act
            var response = await _controller.GetInterviewSchedules(requestdto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<InterviewScheduleDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }


        [Fact]
        public async Task GetInterviewSchedules_ReturnsBadRequest_WithException()
        {
            //Arrange
            int jobId = 92;
            int applicantId = 50;
            string message = "Unexpected error.";

            var requestdto = new RequestInterviewScheduleDto { ApplicantId = applicantId, JobId = jobId };

            _interviewServiceMock
                .Setup(s => s.GetByApplicantAndJobAsync(requestdto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.GetInterviewSchedules(requestdto);

            //Assert
            Assert.NotNull(response);
            var result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<InterviewScheduleDto>>(result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
        }


        [Fact]
        public async Task ScheduleInterview_ReturnsOk_WhenSuccess()
        {
            //Arrange
            int jobid = 3;
            int applicantId = 2;
            var dto=new CreateInterviewScheduleDto { ApplicantId=applicantId, JobId=jobid };
            string message = "Interview scheduled.";
            
            var serviceResult = Result<int>.Success(101, message);
            
            _interviewServiceMock
                .Setup(s => s.AddInterviewScheduleAsync(dto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.ScheduleInterview(dto);
            
            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            Assert.Equal(101, apiResponse.Data);

        }
        [Fact]
        public async Task ScheduleInterview_ReturnsBadRequest_WhenFail()
        {
            //Arrange
            int jobid = 99;
            int applicantId = 25;
            string message = "Record not Found.";
            var dto = new CreateInterviewScheduleDto { ApplicantId = applicantId, JobId = jobid };
            
            var serviceResult = Result<int>.Fail(message);
            
            _interviewServiceMock
                .Setup(s => s.AddInterviewScheduleAsync(dto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.ScheduleInterview(dto);
            
            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            

        }
        [Fact]
        public async Task ScheduleInterview_ReturnsBadRequest_WhenException()
        {
            //Arrange
            int jobid = 99;
            int applicantId = 25;
            string message = "Unexpected error.";
            var dto = new CreateInterviewScheduleDto { ApplicantId = applicantId, JobId = jobid };
            
            _interviewServiceMock
                .Setup(s => s.AddInterviewScheduleAsync(dto))
                .ThrowsAsync(new Exception(message));

            //Act
            var response = await _controller.ScheduleInterview(dto);
            
            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task AddRoundFeebackandRating_ReturnsOk_WithSuccess()
        {
            //Arrange
            int applicantid = 25;
            int jobId = 3;
            int interviewId = 9;
            string message = "Feedback and rating added succesffuly.";
            var dto = new AddRoundFeedbackDto { ApplicantId = applicantid, JobId = jobId };
            
            var serviceResult = Result<int>.Success(interviewId, message);
           
            _interviewServiceMock
                .Setup(s=>s.AddRoundFeedbackAndRating(dto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.AddRoundFeebackandRating(dto);
            
            //Assert
            Assert.NotNull(response);
            var Result=Assert.IsType<OkObjectResult>(response);
            var apiResponse=Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            Assert.Equal(interviewId, apiResponse.Data);

        }
        [Fact]
        public async Task AddRoundFeebackandRating_ReturnsBadRequest_WithFail()
        {
            //Arrange
            int applicantid = 99;
            int jobId = 78;            
            string message = "Validation error.";
            var dto = new AddRoundFeedbackDto { ApplicantId = applicantid, JobId = jobId };
            
            var serviceResult = Result<int>.Fail(message);
           
            _interviewServiceMock
                .Setup(s => s.AddRoundFeedbackAndRating(dto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.AddRoundFeebackandRating(dto);
            
            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
           

        }
        [Fact]
        public async Task AddRoundFeebackandRating_ReturnsBadRequest_WithException()
        {
            //Arrange
            int applicantid = 9;
            int jobId = 8;
            string message = "Unexpected error.";
            var dto = new AddRoundFeedbackDto { ApplicantId = applicantid, JobId = jobId };
            
            _interviewServiceMock
                .Setup(s => s.AddRoundFeedbackAndRating(dto))
                .ThrowsAsync(new Exception(message));
            
            //Act
            var response = await _controller.AddRoundFeebackandRating(dto);
            
            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task UpdateInterviewRound_ReturnsOk_WithSuccess()
        {
            //Arrange
            int id = 3;
            int interviewId = 9;
            int interviewRndId = 7;
            string message = "Interview round updated succesffuly.";
            var dto = new UpdateInterviewRoundDto {Id=id, InterviewerId=interviewId  };
            
            var serviceResult = Result<int>.Success(interviewRndId, message);
            
            _interviewServiceMock
                .Setup(s => s.UpdateInterviewRoundAsync(dto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.UpdateInterviewRound(dto);
            
            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            Assert.Equal(interviewRndId, apiResponse.Data);

        }
        [Fact]
        public async Task UpdateInterviewRound_ReturnsNotFound_WithFail()
        {
            //Arrange
            int id = 99;
            int interviewId = 97;
            string message = "Record not found.";
            var dto = new UpdateInterviewRoundDto { Id = id, InterviewerId = interviewId };
            
            var serviceResult = Result<int>.Fail( message);
            
            _interviewServiceMock
                .Setup(s => s.UpdateInterviewRoundAsync(dto))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.UpdateInterviewRound(dto);
            
            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            

        }
        [Fact]
        public async Task UpdateInterviewRound_ReturnsBadRequest_WithException()
        {
            //Arrange
            int id = 7;
            int interviewId = 8;
            string message = "Unexpeted error.";
            var dto = new UpdateInterviewRoundDto { Id = id, InterviewerId = interviewId };
            
            var serviceResult = Result<int>.Fail(message);
            
            _interviewServiceMock
                .Setup(s => s.UpdateInterviewRoundAsync(dto))
                .ThrowsAsync(new Exception(message));
            
            //Act
            var response = await _controller.UpdateInterviewRound(dto);
            
            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);


        }
        [Fact]
        public async Task DeleteInterviewRound_ReturnsOk_WithSuccess()
        {
            //Arrange
            int id = 3;
            int interviewRndId = 7;
            string message = "Interview round deleted succesffuly.";
            
            var serviceResult = Result<int>.Success(interviewRndId, message);
            
            _interviewServiceMock
                .Setup(s => s.DeleteRoundAsync(id))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.DeleteInterviewRound(id);
            
            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
            Assert.Equal(interviewRndId, apiResponse.Data);

        }
        [Fact]
        public async Task DeleteInterviewRound_ReturnsNotFound_WithFail()
        {
            //Arrange
            int id = 3;
            string message = "Record not found.";

            var serviceResult = Result<int>.Fail(message);
            
            _interviewServiceMock
                .Setup(s => s.DeleteRoundAsync(id))
                .ReturnsAsync(serviceResult);
            
            //Act
            var response = await _controller.DeleteInterviewRound(id);
            
            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);
           

        }
        [Fact]
        public async Task DeleteInterviewRound_ReturnsBadRequest_WithFail()
        {
            //Arrange
            int id = 3;
            string message = "Unexpected error.";

            var serviceResult = Result<int>.Fail(message);
            
            _interviewServiceMock
                .Setup(s => s.DeleteRoundAsync(id))
                .ThrowsAsync(new Exception(message));
            
            //Act
            var response = await _controller.DeleteInterviewRound(id);
            
            //Assert
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(message, apiResponse.Message);


        }

    }


}
