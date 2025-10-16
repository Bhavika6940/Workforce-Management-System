using JobPortal.API.Common;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.Interfaces.Applicants;
using JobPortal.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// Handles applicant-related operations such as creating, updating, deleting, linking, tracking and retrieving applicants.
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ApplicantController : ControllerBase
    {
        private readonly ILogger<ApplicantController> _logger;
        private readonly IApplicantService _applicantService;

        public ApplicantController(ILogger<ApplicantController> logger, IApplicantService applicantService)
        {
            _logger = logger;
            _applicantService = applicantService;
        }

        #region Applicant Endpoints

        /// <summary>
        /// Get a paginated, sortable and searchable list of applicants. 
        /// </summary>
        /// <param name="applicantFilterDto">Pagination, sorting and search parameters.</param>
        /// <returns>A paginated list of applicants with metadata.</returns>
        [HttpGet("get")]
        [HasPermission(Permission.Applicant_ViewAll)]
        public async Task<IActionResult> GetAllApplicants([FromQuery] ApplicantFilterDto applicantFilterDto)
        {
            try
            {
                _logger.LogInformation("Received request to get all applicants");

                var result = await _applicantService.GetAllApplicantsAsync(applicantFilterDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<PaginatedResponse<ApplicantListDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<PaginatedResponse<ApplicantListDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching all applicants : " + ex.Message);
                return BadRequest(ApiResponse<PaginatedResponse<ApplicantListDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all applicant request completed.");
            }
        }


        /// <summary>
        /// Get all applicants.
        /// </summary>
        /// <returns>Applicants details if found; otherwise not found result.</returns>
        [HttpGet("get/all")]
        public async Task<IActionResult> GetAllApplicants()
        {
            try
            {
                var result = await _applicantService.GetAllApplicantsAsync();
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<List<GetAllApplicantDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<List<GetAllApplicantDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetch all applicants: " + ex.Message);
                return BadRequest(ApiResponse<List<GetAllApplicantDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all applicants request completed.");
            }
        }

        /// <summary>
        /// Get a applicant by their unique ID.
        /// </summary>
        /// <param name="id">Applicant ID.</param>
        /// <returns>Applicant details if found; otherwise not found result.</returns>
        [HttpGet("get/{id}")]
        [HasPermission(Permission.Applicant_View)]
        public async Task<IActionResult> GetApplicantById(int id)
        {
            try
            {
                var result = await _applicantService.GetApplicantByIdAsync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<ApplicantDto>.FailResponse(result.Message));

                return Ok(ApiResponse<ApplicantDto>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while get applicant by id : " + ex.Message);
                return BadRequest(ApiResponse<ApplicantDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get applicant by id request completed.");
            }
        }

        /// <summary>
        /// Get all linked job applicants.
        /// </summary>
        /// <returns>Linked Applicant and Job details if found; otherwise not found result.</returns>
        [HttpGet("get/all/link/job-applicant")]
        public async Task<IActionResult> GetAllLinkedJobApplicants()
        {
            try
            {
                var result = await _applicantService.GetAllLinkedJobApplicantAsync();
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<List<JobApplicantLinkDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<List<JobApplicantLinkDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching all linked applicant to job: " + ex.Message);
                return BadRequest(ApiResponse<List<JobApplicantLinkDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get linked applicant to job by id request completed.");
            }
        }

        /// <summary>
        ///  Track applicant progress by their unique ID.
        /// </summary>
        /// <param name="id">Applicant id</param>
        /// <returns>Applicant details if found; otherwise not found result.</returns>
        [HttpGet("track-applicant/{id}")]
        [HasPermission(Permission.Applicant_Track)]
        public async Task<IActionResult> TrackApplicantProgress(int id)
        {
            try
            {
                var result = await _applicantService.TrackApplicantProgressAsync(id);
                if(!result.IsSuccess)
                    return NotFound(ApiResponse<TrackApplicantDto>.FailResponse(result.Message));

                return Ok(ApiResponse<TrackApplicantDto>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while track applicant by id : " + ex.Message);
                return BadRequest(ApiResponse<TrackApplicantDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Track applicant progress request completed.");
            }
        }

        /// <summary>
        /// Link a applicant to specific job opening
        /// </summary>
        /// <param name="linkApplicantDto">Applicant id, job id and the status code</param>
        /// <returns>Linked applicant job id</returns>
        [HttpPost("link-applicant")]
        [HasPermission(Permission.Applicant_Link)]
        public async Task<IActionResult> LinkApplicant(LinkApplicantDto linkApplicantDto)
        {
            try
            {
                var result = await _applicantService.LinkApplicantAsync(linkApplicantDto);
                if(!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while link applicant to id : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Link applicant progress request completed.");
            }
        }

        /// <summary>
        /// Change a applicant status of job opening
        /// </summary>
        /// <param name="changeApplicantStatusDto">Applicant id and status code id</param>
        /// <returns>Changed status of  applicant job id</returns>
        [HttpPost("set-status")]
        [HasPermission(Permission.ApplicantEvaluation_Change_Status)]
        public async Task<IActionResult> ChangeApplicantStatus(ChangeApplicantStatusDto changeApplicantStatusDto)
        {
            try
            {
                var result = await _applicantService.ChangeApplicantStatusAsync(changeApplicantStatusDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while changing applicant status : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Link applicant progress request completed.");
            }
        }

        /// <summary>
        /// Create a new applicant.
        /// </summary>
        /// <param name="createApplicantDto">Applicant data to create</param>
        /// <returns>Created applicant id.</returns>
        [HttpPost("add")]
        [HasPermission(Permission.Applicant_Create)]
        public async Task<IActionResult> AddApplicant([FromForm] CreateApplicantDto createApplicantDto)
        {
            try
            {
                var result = await _applicantService.AddApplicantAsync(createApplicantDto);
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
                _logger.LogInformation("Create applicant profile request completed.");
            }
        }

        /// <summary>
        /// Updates an existing applicant.
        /// </summary>
        /// <param name="updateApplicantDto">Updated applicant data.</param>
        /// <returns>Updated applicant id if applicant exits; otherwise not found result.</returns>
        [HttpPut("update")]
        [HasPermission(Permission.Applicant_Edit)]
        public async Task<IActionResult> UpdateApplicant([FromBody] UpdateApplicantDto updateApplicantDto)
        {
            try
            {
                var result = await _applicantService.UpdateApplicantAsync(updateApplicantDto);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<string>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while updating existing applicant : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Update applicant profile request completed.");
            }
        }

        /// <summary>
        /// Deletes a applicant by ID.
        /// </summary>
        /// <param name="id">ID of applicant to delete.</param>
        /// <returns>Deleted applicant id if applicant exists; otherwise not found result.</returns>
        [HttpDelete("delete/{id}")]
        [HasPermission(Permission.Applicant_Delete)]
        public async Task<IActionResult> DeleteApplicant(int id)
        {
            try
            {
                var result = await _applicantService.DeleteApplicantAsync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while deleting existing applicant : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Delete applicant profile request completed.");
            }
        }

        #endregion

    }
}