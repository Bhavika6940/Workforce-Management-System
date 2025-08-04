using JobPortal.API.Common;
using JobPortal.Application.DTOs.Interview;
using JobPortal.Application.DTOs.InterviewSchedule;
using JobPortal.Application.Interfaces.InterviewSchedules;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    [EnableCors("_allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin, HRManager")]
    public class InterviewScheduleController : ControllerBase
    {
        private readonly ILogger<InterviewScheduleController> _logger;
        private readonly IInterviewScheduleService _interviewScheduleService;

        public InterviewScheduleController(ILogger<InterviewScheduleController> logger, IInterviewScheduleService interviewScheduleService)
        {
            _logger = logger;
            _interviewScheduleService = interviewScheduleService;
        }

        /// <summary>
        /// Get interview schedule and rounds of applicant and job 
        /// </summary>
        /// <param name="requestInterviewScheduleDto">Applicant id, job id</param>
        /// <returns>Interview schedule and round details</returns>
        [HttpPost("get")]
        public async Task<IActionResult> GetInterviewSchedules([FromBody] RequestInterviewScheduleDto requestInterviewScheduleDto)
        {
            try
            {
                var result = await _interviewScheduleService.GetByApplicantAndJobAsync(requestInterviewScheduleDto);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<InterviewScheduleDto>.FailResponse(result.Message));

                return Ok(ApiResponse<InterviewScheduleDto>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while creating new applicant : " + ex.Message);
                return BadRequest(ApiResponse<InterviewScheduleDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Create applicant profile request completed.");
            }
        }

        /// <summary>
        /// Create a interview schedule if not exist; otherwise create new round
        /// </summary>
        /// <param name="createInterviewScheduleDto">Applicant id, job id, interviewer id and details</param>
        /// <returns>Created interview schedule round id</returns>
        [HttpPost("add")]
        public async Task<IActionResult> ScheduleInterview([FromBody] CreateInterviewScheduleDto createInterviewScheduleDto)
        {
            try
            {
                var result = await _interviewScheduleService.AddInterviewScheduleAsync(createInterviewScheduleDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while creating new applicant : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Create applicant profile request completed.");
            }
        }
    }
}
