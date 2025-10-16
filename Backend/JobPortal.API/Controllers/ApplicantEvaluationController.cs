using JobPortal.API.Common;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.ApplicantEvaluation;
using JobPortal.Application.Interfaces.ApplicantEvaluations;
using JobPortal.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// Handles applicant evaluations related operations such as assigning, updating, deleting and retrieving applicant evaluations.
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ApplicantEvaluationController : ControllerBase
    {
        private readonly ILogger<ApplicantEvaluationController> _logger;
        private readonly IApplicantEvaluationService _applicantEvaluationService;

        public ApplicantEvaluationController(ILogger<ApplicantEvaluationController> logger, IApplicantEvaluationService applicantEvaluationService)
        {
            _logger = logger;
            _applicantEvaluationService = applicantEvaluationService;
        }

        #region Applicant Evaluations Endpoints

        /// <summary>
        /// Get a paginated, sortable and searchable list of applicants. 
        /// </summary>
        /// <param name="applicantEvaluationFilterDto">Pagination, sorting and search parameters.</param>
        /// <returns>A paginated list of applicants evaluation with metadata</returns>
        [HttpGet("get")]
        [HasPermission(Permission.ApplicantEvaluation_ViewAll)]
        public async Task<IActionResult> GetAllApplicantEvaluation([FromQuery] ApplicantEvaluationFilterDto applicantEvaluationFilterDto)
        {
            try
            {
                var result = await _applicantEvaluationService.GetAllApplicantEvaluationAsync(applicantEvaluationFilterDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<PaginatedResponse<ApplicantEvaluationDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<PaginatedResponse<ApplicantEvaluationDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching all applicant evaluation : " + ex);
                return BadRequest(ApiResponse<PaginatedResponse<ApplicantEvaluationDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all applicant evaluation attempt completed.");
            }
        }

        /// <summary>
        /// Get all evaluated applicants.
        /// </summary>
        /// <returns>All evaluated applicants details if found; otherwise not found result.</returns>
        [HttpGet("get/all/evaluated/job-applicant")]
        public async Task<IActionResult> GetAllEvaluatedApplicants()
        {
            try
            {
                var result = await _applicantEvaluationService.GetAllEvaluatedApplicantAsync();
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<List<EvaluatedApplicantDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<List<EvaluatedApplicantDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching all evaluated applicants: " + ex.Message);
                return BadRequest(ApiResponse<List<EvaluatedApplicantDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get evaluated applicants request completed.");
            }
        }

        /// <summary>
        /// Get applicant evaluation details
        /// </summary>
        /// <param name="applicantId">Applicant id</param>
        /// <returns>Applicant evaluation status and details</returns>
        [HttpGet("get/{id}")]
        [HasPermission(Permission.ApplicantEvaluation_View)]
        public async Task<IActionResult> GetApplicantEvaluation(int id)
        {
            try
            {
                var result = await _applicantEvaluationService.GetApplicantEvaluationAsync(id);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<ApplicantEvaluationDto>.FailResponse(result.Message));

                return Ok(ApiResponse<ApplicantEvaluationDto>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching applicant evaluation : " + ex);
                return BadRequest(ApiResponse<ApplicantEvaluationDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get applicant evaluation attempt completed for id: {id}", id);
            }
        }

        /// <summary>
        /// Change application evaluation status 
        /// </summary>
        /// <param name="changeApplicantEvaluation">Id, Status Code Id</param>
        /// <returns>Applicant Id of applicant evaluation</returns>
        [HttpPut("set-status")]
        [HasPermission(Permission.ApplicantEvaluation_Change_Status)]
        public async Task<IActionResult> ChangeApplicantEvaluationStatus(ChangeApplicantEvaluationStatusDto changeApplicantEvaluation)
        {
            try
            {
                var result = await _applicantEvaluationService.ChangeApplicantEvaluationStatusAsync(changeApplicantEvaluation);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while change applicant evaluation : " + ex);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Change applicant evaluation attempt completed for applicant: {applicantId}", changeApplicantEvaluation.Id);
            }
        }


        /// <summary>
        /// Assign applicant and job profile to manager for screening 
        /// </summary>
        /// <param name="assignHiringManagerDto">Hiring manager id, job id and applicant id</param>
        /// <returns>Applicant Evaluation assigned id</returns>
        [HttpPost("assign")]
        [HasPermission(Permission.ApplicantEvaluation_Assign)]
        public async Task<IActionResult> AssignHiringManager([FromBody] AssignHiringManagerDto assignHiringManagerDto)
        {
            try
            {
                var result = await _applicantEvaluationService.AssignHiringManagerAsync(assignHiringManagerDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while assign hiring manager fro applicant evaluation: " + ex);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Assign hiring manager attempt completed for applicant: {applicantId}", assignHiringManagerDto.ApplicantId);
            }
        }

        /// <summary>
        /// Update application evaluation hiring manager and other details 
        /// </summary>
        /// <param name="updateApplicantEvaluation">Id, Hiring Manager id, status id</param>
        /// <returns>Applicant Id of applicant evaluation</returns>
        [HttpPut("update")]
        [HasPermission(Permission.ApplicantEvaluation_Update)]
        public async Task<IActionResult> UpdateApplicantEvaluation(UpdateApplicantEvaluationDto updateApplicantEvaluation)
        {
            try
            {
                var result = await _applicantEvaluationService.UpdateApplicantEvaluationAsync(updateApplicantEvaluation);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while updating applicant evaluation : " + ex);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Update applicant evaluation attempt completed for applicant: {applicantId}", updateApplicantEvaluation.Id);
            }
        }

        /// <summary>
        /// Delete applicant evaluation
        /// </summary>
        /// <param name="id">Applicant ID</param>
        /// <returns>Deleted applicant Id</returns>
        [HttpDelete("delete/{id}")]
        [HasPermission(Permission.ApplicantEvaluation_Delete)]
        public async Task<IActionResult> DeleteApplicantEvaluation(int id)
        {
            try
            {
                var result = await _applicantEvaluationService.DeleteApplicantEvaluationAsync(id);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while deleting applicant evaluation : " + ex);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Delete applicant evaluation attempt completed for id: {id}", id);
            }
        }

        #endregion

    }
}