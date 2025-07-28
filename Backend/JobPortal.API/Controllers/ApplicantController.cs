using JobPortal.API.Common;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.Resume;
using JobPortal.Application.Interfaces.Applicants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    [EnableCors("_allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin, HiringManager")]
    public class ApplicantController : Controller
    {

        private readonly IApplicantService _applicantService;

        public ApplicantController(IApplicantService applicantService)
        {
            _applicantService = applicantService;
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetAllApplicants()
        {
            try
            {
                var jobs = await _applicantService.GetAllApplicantsAsync();
                return Ok(ApiResponse<IEnumerable<ApplicantListDto>>.SuccessResponse(jobs, "Applicants retrieved successfully..!!!"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetApplicantById(int id)
        {
            try
            {
                var applicant = await _applicantService.GetApplicantByIdAsync(id);
                return Ok(ApiResponse<ApplicantDto>.SuccessResponse(applicant, "Applicant retrieved successfully..!!!"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [HttpGet("track-applicant/{id}")]
        public async Task<IActionResult> TrackApplicantProgress(int id)
        {
            try
            {
                var applicant = await _applicantService.TrackApplicantProgressAsync(id);
                return Ok(ApiResponse<TrackApplicantDto>.SuccessResponse(applicant, "Applicant progress retrieved successfully..!!!"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [HttpPost("link-applicant/{id}")]
        public async Task<IActionResult> LinkApplicant(int id)
        {
            try
            {
                await _applicantService.LinkApplicantAsync(id);
                return Ok(ApiResponse<ApplicantDto>.SuccessResponse(null, "Applicant linked to job successfully..!!!"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [HttpPost("upload-resume")]
        public async Task<IActionResult> UploadResume([FromForm] ResumeUploadDto resumeUploadDto)
        {
            try
            {
                var result = await _applicantService.UploadResumeAsync(resumeUploadDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddApplicant([FromBody] CreateApplicantDto createApplicantDto)
        {
            try
            {
                var result = await _applicantService.AddApplicantAsync(createApplicantDto);
                if(!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateApplicant([FromBody] UpdateApplicantDto updateApplicantDto)
        {
            try
            {
                await _applicantService.UpdateApplicantAsync(updateApplicantDto);
                return Ok(ApiResponse<string>.SuccessResponse(null, "Applicant updated successfully.."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteApplicant(int id)
        {
            try
            {
                await _applicantService.DeleteApplicantAsync(id);
                return Ok(ApiResponse<string>.SuccessResponse(null, "Applicant deleted successfully.."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }
    }
}