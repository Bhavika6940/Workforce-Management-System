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
            _applicantServiceMock= new Mock<IApplicantService>();   
            _controller=new ApplicantController(_iloggerMock.Object, _applicantServiceMock.Object);  

        }
        [Fact]
        public async Task GetAllApplicants_ReturnsOk_WithSuccess()
        {
            var filterdto = new ApplicantFilterDto();
            var data = new PaginatedResponse<ApplicantListDto>
            (
                new List<ApplicantListDto> { new ApplicantListDto { Id = 1 } },
                totalCount: 1,
                pageNumber: 1,
                pageSize: 10
            );
            var serviceResult = Result<PaginatedResponse<ApplicantListDto>>.Success(data, "Retrieved the records successfully");
            _applicantServiceMock
                .Setup(s => s.GetAllApplicantsAsync(filterdto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.GetAllApplicants(filterdto);
            Assert.NotNull(response);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<ApplicantListDto>>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(data, apiResponse.Data);
            Assert.Single(apiResponse.Data.Data);
            Assert.Equal("Retrieved the records successfully", apiResponse.Message);


        }
        [Fact]
        public async Task GetAllApplicants_ReturnsBadRequest_WithFail()
        {
            var filterdto = new ApplicantFilterDto();
           
           
            var serviceResult = Result<PaginatedResponse<ApplicantListDto>>.Fail( "Records not found");
            _applicantServiceMock
                .Setup(s => s.GetAllApplicantsAsync(filterdto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.GetAllApplicants(filterdto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<ApplicantListDto>>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Records not found", apiResponse.Message);


        }
        [Fact]
        public async Task GetAllApplicants_ReturnsBadRequest_WithException()
        {
            var filterdto = new ApplicantFilterDto();


            
            _applicantServiceMock
                .Setup(s => s.GetAllApplicantsAsync(filterdto))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.GetAllApplicants(filterdto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<PaginatedResponse<ApplicantListDto>>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);


        }
        [Fact]
        public async Task GetApplicantById_ReturnsOk_WithSuccess()
        {
            var applicantId = 1;
           var dto= new ApplicantDto { Id=applicantId};
            var serviceResult = Result<ApplicantDto>.Success(dto, "Found the record successfully");
            _applicantServiceMock
                .Setup(s => s.GetApplicantByIdAsync(applicantId))
                .ReturnsAsync(serviceResult);
            var response = await _controller.GetApplicantById(applicantId);
            Assert.NotNull(response);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<ApplicantDto>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(dto, apiResponse.Data);
            
            Assert.Equal("Found the record successfully", apiResponse.Message);


        }
        [Fact]
        public async Task GetApplicantById_ReturnsNotFound_WithFail()
        {
            var applicantId = 99;
            var failureMessage = "Applicant profile not found";
            var dto = new ApplicantDto { Id = applicantId };
            var serviceResult = Result<ApplicantDto>.Fail("Applicant profile not found");
            _applicantServiceMock
                .Setup(s => s.GetApplicantByIdAsync(applicantId))
                .ReturnsAsync(serviceResult);
            var response = await _controller.GetApplicantById(applicantId);
            Assert.NotNull(response);
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<string>>(notFoundResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal(failureMessage, apiResponse.Message);


        }
        [Fact]
        public async Task GetApplicantById_ReturnsBadRequest_WithException()
        {
            var applicantId = 5;
           
            
            _applicantServiceMock
                .Setup(s => s.GetApplicantByIdAsync(applicantId))
                .ThrowsAsync(new Exception ("Unexpected error"));
            var response = await _controller.GetApplicantById(applicantId);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<string>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);


        }
        [Fact]
        public async Task TrackApplicantProgress_ReturnsOk_WithSuccess()
        {
            var applicantId = 1;
            var dto = new TrackApplicantDto {ApplicantId = applicantId };
            var serviceResult = Result<TrackApplicantDto>.Success(dto, "Found the record successfully");
            _applicantServiceMock
                .Setup(s => s.TrackApplicantProgressAsync(applicantId))
                .ReturnsAsync(serviceResult);
            var response = await _controller.TrackApplicantProgress(applicantId);
            Assert.NotNull(response);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<TrackApplicantDto>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(dto, apiResponse.Data);

            Assert.Equal("Found the record successfully", apiResponse.Message);


        }
        [Fact]
        public async Task TrackApplicantProgress_ReturnsNotFound_WithFail()
        {
            var applicantId = 1;
            
            var serviceResult = Result<TrackApplicantDto>.Fail("Record not found");
            _applicantServiceMock
                .Setup(s => s.TrackApplicantProgressAsync(applicantId))
                .ReturnsAsync(serviceResult);
            var response = await _controller.TrackApplicantProgress(applicantId);
            Assert.NotNull(response);
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<TrackApplicantDto>>(notFoundResult.Value);
            Assert.False(apiResponse.Success);

            Assert.Equal("Record not found", apiResponse.Message);


        }
        [Fact]
        public async Task TrackApplicantProgress_ReturnsBadRequest_WithException()
        {
            var applicantId = 1;
            _applicantServiceMock
                .Setup(s => s.TrackApplicantProgressAsync(applicantId))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.TrackApplicantProgress(applicantId);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<TrackApplicantDto>>(badReqResult.Value);
            Assert.False(apiResponse.Success);

            Assert.Equal("Unexpected error", apiResponse.Message);


        }
        [Fact]
        public async Task LinkApplicant_ReturnsOk_WithSuccess()
        {
            int applicantId = 1;
            int jobId = 2;
            var dto = new LinkApplicantDto { ApplicantId = applicantId ,JobId=jobId};
            var serviceResult = Result<int>.Success(dto.JobId, "Uploaded the record successfully");
            _applicantServiceMock
                .Setup(s => s.LinkApplicantAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.LinkApplicant(dto);
            Assert.NotNull(response);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(dto.JobId, apiResponse.Data);
            Assert.Equal("Uploaded the record successfully", apiResponse.Message);


        }
        [Fact]
        public async Task LinkApplicant_ReturnsBadRequest_WithFail()
        {
            int applicantId = 99;
            int jobId = 2;
            var dto = new LinkApplicantDto { ApplicantId = applicantId, JobId = jobId };
            var serviceResult = Result<int>.Fail("Validation Failed");
            _applicantServiceMock
                .Setup(s => s.LinkApplicantAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.LinkApplicant(dto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Validation Failed", apiResponse.Message);

        }
        [Fact]
        public async Task LinkApplicant_ReturnsBadRequest_WithException()
        {
            int applicantId = 99;
            int jobId = 2;
            var dto = new LinkApplicantDto { ApplicantId = applicantId, JobId = jobId };
            _applicantServiceMock
                .Setup(s => s.LinkApplicantAsync(dto))
                .ThrowsAsync(new Exception("Unexpected Error"));
            var response = await _controller.LinkApplicant(dto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected Error", apiResponse.Message);


        }
        [Fact]
        public async Task AddApplicant_ReturnsOk_WithSuccess()
        {
            int applicantId = 1;
            
            var dto = new CreateApplicantDto { FirstName = "Alex" };
            var serviceResult = Result<int>.Success(applicantId, "Uploaded the record successfully");
            _applicantServiceMock
                .Setup(s => s.AddApplicantAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.AddApplicant(dto);
            Assert.NotNull(response);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(applicantId, apiResponse.Data);
            Assert.Equal("Uploaded the record successfully", apiResponse.Message);


        }
        [Fact]
        public async Task AddApplicant_ReturnsBadRequest_WithFail()
        {
            

            var dto = new CreateApplicantDto { FirstName = "Alex" };
            var serviceResult = Result<int>.Fail("Unable to upload the record");
            _applicantServiceMock
                .Setup(s => s.AddApplicantAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.AddApplicant(dto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unable to upload the record", apiResponse.Message);
        }
        [Fact]
        public async Task AddApplicant_ReturnsBadRequest_WithException()
        {

            var dto = new CreateApplicantDto { FirstName = "Alex" };
            var serviceResult = Result<int>.Fail("Unable to upload the record");
            _applicantServiceMock
                .Setup(s => s.AddApplicantAsync(dto))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.AddApplicant(dto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);
        }
        [Fact]
        public async Task UpdateApplicant_ReturnsOk_WithSuccess()
        {
            int applicantId = 1;

            var dto = new UpdateApplicantDto { FirstName = "Alex" };
            var serviceResult = Result<int>.Success(applicantId, "Updated the record successfully");
            _applicantServiceMock
                .Setup(s => s.UpdateApplicantAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.UpdateApplicant(dto);
            Assert.NotNull(response);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(applicantId, apiResponse.Data);
            Assert.Equal("Updated the record successfully", apiResponse.Message);


        }
        [Fact]
        public async Task UpdateApplicant_ReturnsNotFound_WithFail()
        {
            
            var dto = new UpdateApplicantDto { FirstName = "Alex" };
            var serviceResult = Result<int>.Fail("Record cannot be found");
            _applicantServiceMock
                .Setup(s => s.UpdateApplicantAsync(dto))
                .ReturnsAsync(serviceResult);
            var response = await _controller.UpdateApplicant(dto);
            Assert.NotNull(response);
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<string>>(notFoundResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Record cannot be found", apiResponse.Message);


        }
        [Fact]
        public async Task UpdateApplicant_ReturnsBadRequest_WithException()
        {

            var dto = new UpdateApplicantDto { FirstName = "Alex" };
            
            _applicantServiceMock
                .Setup(s => s.UpdateApplicantAsync(dto))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.UpdateApplicant(dto);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);


        }
        [Fact]
        public async Task DeleteApplicant_ReturnsOk_WithSuccess()
        {
            int applicantId = 1;

            var dto = new ApplicantDto { Id=applicantId,FirstName = "Alex" };
            var serviceResult = Result<int>.Success(applicantId, "Deleted the record successfully");
            _applicantServiceMock
                .Setup(s => s.DeleteApplicantAsync(applicantId))
                .ReturnsAsync(serviceResult);
            var response = await _controller.DeleteApplicant(applicantId);
            Assert.NotNull(response);
            var okResult = Assert.IsType<OkObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(okResult.Value);
            Assert.True(apiResponse.Success);
            Assert.Equal(applicantId, apiResponse.Data);
            Assert.Equal("Deleted the record successfully", apiResponse.Message);


        }
        [Fact]
        public async Task DeleteApplicant_ReturnsNotFound_WithFail()
        {
            int applicantId = 99;

            var dto = new ApplicantDto { Id = applicantId, FirstName = "Alex" };
            var serviceResult = Result<int>.Fail( "No record found");
            _applicantServiceMock
                .Setup(s => s.DeleteApplicantAsync(applicantId))
                .ReturnsAsync(serviceResult);
            var response = await _controller.DeleteApplicant(applicantId);
            Assert.NotNull(response);
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(notFoundResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("No record found", apiResponse.Message);


        }
        [Fact]
        public async Task DeleteApplicant_ReturnsBadRequest_WithException()
        {
            int applicantId = 5;
            var dto = new ApplicantDto { Id = applicantId, FirstName = "Alex" };
            _applicantServiceMock
                .Setup(s => s.DeleteApplicantAsync(applicantId))
                .ThrowsAsync(new Exception("Unexpected error"));
            var response = await _controller.DeleteApplicant(applicantId);
            Assert.NotNull(response);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<int>>(badReqResult.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);


        }
        [Fact]
        public async Task UploadResume_ReturnsOk_WithSuccess()
        {
            int resumeId = 5;
            int applicantId = 4;
            var dto = new FileUploadDto { ApplicantId = applicantId };
            var serviceResult = Result<int>.Success(resumeId, "Resume uploaded successfully");
            _applicantServiceMock
                .Setup(s=>s.UpdateResumeAsync(dto))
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
            _applicantServiceMock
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
           
            _applicantServiceMock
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
            _applicantServiceMock
                .Setup(s=>s.GetResumeFileAsync(applicantId))
                .ReturnsAsync(serviceResult);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()

            };
            var response = await _controller.ViewResume(applicantId);
            var fileResult=Assert.IsType<FileContentResult>(response);
            Assert.Equal(fileBytes,fileResult.FileContents);
            Assert.Equal("application/pdf",fileResult.ContentType);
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
            _applicantServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ReturnsAsync(serviceResult);
           
            var response = await _controller.ViewResume(applicantId);
            Assert.NotNull(response);
            var Result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Not found",apiResponse.Message);
            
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
            
            _applicantServiceMock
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
            var content=new byte[] {1,2,3,4};
            var dto = new FileResponseDto
            {
                Id = applicantId,
                Content = content,
                ContentType = "application/pdf"
            };
            var serviceResult = Result<FileResponseDto>.Success(dto, "Success");
            _applicantServiceMock
                .Setup(s=>s.GetResumeFileAsync(applicantId))
                .ReturnsAsync(serviceResult);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
            var response = await _controller.DownloadResume(applicantId);
            Assert.NotNull(response);
            var fileResult=Assert.IsType<FileContentResult>(response);
            Assert.Equal(dto.ContentType,fileResult.ContentType);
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
            _applicantServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ReturnsAsync(serviceResult);
            
            var response = await _controller.DownloadResume(applicantId);
            Assert.NotNull(response);
            var Result = Assert.IsType<NotFoundObjectResult>(response);
            var apiResponse=Assert.IsType<ApiResponse<FileResponseDto>>(Result.Value);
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
            
            _applicantServiceMock
                .Setup(s => s.GetResumeFileAsync(applicantId))
                .ThrowsAsync(new Exception("Unexpected error"));

            var response = await _controller.DownloadResume(applicantId);
            Assert.NotNull(response);
            var Result = Assert.IsType<BadRequestObjectResult>(response);
            var apiResponse = Assert.IsType<ApiResponse<FileResponseDto>>(Result.Value);
            Assert.False(apiResponse.Success);
            Assert.Equal("Unexpected error", apiResponse.Message);

        }
        [Fact]
        public async Task UploadCoverLetter_ReturnsOk_WhenSuccess()
        {
            int coverLetterId = 1;
            int applicantId = 2;
            var dto = new FileUploadDto { ApplicantId = applicantId };
            var serviceResult = Result<int>.Success(coverLetterId, "Uploaded the cover letter successfully");
            _applicantServiceMock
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
            _applicantServiceMock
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
            
            _applicantServiceMock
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
            var dto=new FileResponseDto {
                Id = applicantId,
                Content = fileBytes,
                FileName = "coverletter.pdf",
                ContentType = "application/pdf"
            };
            
            var serviceResult = Result<FileResponseDto>.Success(dto, "Success");
            _applicantServiceMock
                .Setup(s=>s.GetCoverLetterFileAsync(applicantId))
                .ReturnsAsync(serviceResult);
            var callResult = await _applicantServiceMock.Object.GetCoverLetterFileAsync(applicantId);
            Console.WriteLine($"Mock returned IsSuccess: {callResult.IsSuccess}, Content length: {callResult.Data?.Content?.Length}");

            _controller.ControllerContext = new ControllerContext()
            {
                HttpContext = new DefaultHttpContext()
            };
               
            var response = await _controller.ViewCoverLetter(applicantId);
            Assert.NotNull(response);
            var Result= Assert.IsType<FileContentResult>(response);
            Assert.Equal(dto.Content.Length, Result.FileContents.Length);   
            Assert.Equal(dto.Content,Result.FileContents);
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
            _applicantServiceMock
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
          
            _applicantServiceMock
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
                ContentType="application/pdf",
                FileName="coverletter.pdf"
            };

            var serviceResult = Result<FileResponseDto>.Success(dto, "Success");
            _applicantServiceMock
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
            _applicantServiceMock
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

            _applicantServiceMock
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

