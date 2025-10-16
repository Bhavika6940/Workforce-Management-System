using JobPortal.API.Common;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Interview;
using JobPortal.Application.DTOs.InterviewSchedule;
using JobPortal.Application.Interfaces.InterviewSchedules;
using JobPortal.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// Handles interview schedule related operations such as scheduling, updating, deleting and retrieving interview schedule and rounds.
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InterviewScheduleController : ControllerBase
    {
        private readonly ILogger<InterviewScheduleController> _logger;
        private readonly IInterviewScheduleService _interviewScheduleService;

        public InterviewScheduleController(ILogger<InterviewScheduleController> logger, IInterviewScheduleService interviewScheduleService)
        {
            _logger = logger;
            _interviewScheduleService = interviewScheduleService;
        }

        #region Interview Schedule Endpoints

        /// <summary>
        /// Get a paginated, sortable and searchable list of interview schedules. 
        /// </summary>
        /// <param name="interviewFilterDto">Pagination, sorting and search parameters.</param>
        /// <returns>A paginated list of interview schedules with metadata.</returns>
        [HttpGet("all/get")]
        [HasPermission(Permission.InterviewSchedule_ViewAll)]
        public async Task<IActionResult> GetAllInterviewSchedule([FromQuery] InterviewFilterDto interviewFilterDto)
        {
            try
            {
                _logger.LogInformation("Received request to get all interview schedule and rounds");

                var result = await _interviewScheduleService.GetInterviewScheduleAndRoundAsync(interviewFilterDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<PaginatedResponse<InterviewFlatDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<PaginatedResponse<InterviewFlatDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching all interview schedule and round : " + ex.Message);
                return BadRequest(ApiResponse<PaginatedResponse<InterviewFlatDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all interview schedule and rounds request completed.");
            }
        }

        /// <summary>
        /// Get interview schedule and rounds of applicant and job 
        /// </summary>
        /// <param name="requestInterviewScheduleDto">Applicant id, job id</param>
        /// <returns>Interview schedule and round details</returns>
        [HttpPost("get")]
        [HasPermission(Permission.InterviewSchedule_View)]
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
                _logger.LogError("Exception occurred while creating new applicant : " + ex.Message);
                return BadRequest(ApiResponse<InterviewScheduleDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get interview schedules request completed.");
            }
        }

        /// <summary>
        /// Create a interview schedule if not exist; otherwise create new round
        /// </summary>
        /// <param name="createInterviewScheduleDto">Applicant id, job id, interviewer id and details</param>
        /// <returns>Created interview schedule round id</returns>
        [HttpPost("add")]
        [HasPermission(Permission.InterviewSchedule_Create)]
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
                _logger.LogError("Exception occurred while creating interview schedule : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Schedule interview request completed.");
            }
        }

        /// <summary>
        /// Add round feedback and rating 
        /// </summary>
        /// <param name="addRoundFeedbackDto">Applicant id, job id and round number</param>
        /// <returns>Interview round id</returns>
        [HttpPost("add/feedback")]
        [HasPermission(Permission.InterviewSchedule_Feedback)]
        public async Task<IActionResult> AddRoundFeedbackAndRating(AddRoundFeedbackDto addRoundFeedbackDto)
        {
            try
            {
                var result = await _interviewScheduleService.AddRoundFeedbackAndRating(addRoundFeedbackDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while creating new applicant : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Add round feedback and rating");
            }
        }

        /// <summary>
        /// Update interview round date, details, status code id 
        /// </summary>
        /// <param name="updateInterviewRoundDto">Interview round id, Interviewer id and interview date, details and status code id </param>
        /// <returns>Updated interview round id</returns>
        [HttpPut("update")]
        [HasPermission(Permission.InterviewSchedule_Update)]
        public async Task<IActionResult> UpdateInterviewRound([FromBody] UpdateInterviewRoundDto updateInterviewRoundDto)
        {
            try
            {
                var result = await _interviewScheduleService.UpdateInterviewRoundAsync(updateInterviewRoundDto);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while updating interview schedule : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Update interview schedule request completed.");
            }
        }

        /// <summary>
        /// Delete interview round
        /// </summary>
        /// <param name="id">Interview round id.</param>
        /// <returns>Deleted interview round id.</returns>
        [HttpDelete("delete/{id}")]
        [HasPermission(Permission.InterviewSchedule_Delete)]
        public async Task<IActionResult> DeleteInterviewRound(int id)
        {
            try
            {
                var result = await _interviewScheduleService.DeleteRoundAsync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while updating interview schedule : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Update interview schedule request completed.");
            }
        }

        #endregion
    }
}