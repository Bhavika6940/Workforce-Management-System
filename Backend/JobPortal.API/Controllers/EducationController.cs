using DocumentFormat.OpenXml.Office2010.Excel;
using JobPortal.API.Common;
using JobPortal.Application.DTOs.Education;
using JobPortal.Application.Interfaces.Educations;
using JobPortal.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// This is used for applicant education details.
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EducationController : ControllerBase
    {
        private readonly ILogger<EducationController> _logger;
        private readonly IEducationService _educationService;

        public EducationController(ILogger<EducationController> logger, IEducationService educationService)
        {
            _logger = logger;
            _educationService = educationService;
        }

        #region Education Endpoints

        /// <summary>
        /// Get a education by applicant ID.
        /// </summary>
        /// <param name="id">Applicant ID.</param>
        /// <returns>Education details if found; otherwise not found result.</returns>
        [HttpGet("get/applicant/{id}")]
        [HasPermission(Permission.Applicant_Edit)]
        public async Task<IActionResult> GetByApplicantId(int id)
        {
            try
            {
                var result = await _educationService.GetByApplicantIdAsync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<List<EducationDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<List<EducationDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching education by applicant id : " + ex.Message);
                return BadRequest(ApiResponse<List<EducationDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get education by applicant id request completed for education {id}", id);
            }
        }

        /// <summary>
        /// Get a education by their unique ID.
        /// </summary>
        /// <param name="id">Education ID.</param>
        /// <returns>Education details if found; otherwise not found result.</returns>
        [HttpGet("get/{id}")]
        [HasPermission(Permission.Applicant_View)]
        public async Task<IActionResult> GetByEducationId(int id)
        {
            try
            {
                var result = await _educationService.GetByEducationIdAsync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<EducationDto>.FailResponse(result.Message));

                return Ok(ApiResponse<EducationDto>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching education by id : " + ex.Message);
                return BadRequest(ApiResponse<EducationDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get education by id request completed for education {id}", id);
            }
        }

        /// <summary>
        /// Create a new education.
        /// </summary>
        /// <param name="createEducationDto">Education data to create.</param>
        /// <returns>Created education id.</returns>
        [HttpPost("add")]
        [HasPermission(Permission.Applicant_Create)]
        public async Task<IActionResult> AddEducation([FromBody] CreateEducationDto createEducationDto)
        {
            try
            {
                var result = await _educationService.AddEducationAsync(createEducationDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while creating new education : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Create education request completed for applicant : {applicantId}", createEducationDto.ApplicantId);
            }
        }

        /// <summary>
        /// Updates an existing education.
        /// </summary>
        /// <param name="updateEducationDto">Updated education data</param>
        /// <returns>Updated education id if education exits; otherwise not found result.</returns>
        [HttpPut("update")]
        [HasPermission(Permission.Applicant_Edit)]
        public async Task<IActionResult> UpdateEducation([FromBody] UpdateEducationDto updateEducationDto)
        {
            try
            {
                var result = await _educationService.UpdateEducationAsync(updateEducationDto);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while updating education : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Update education request completed for educationId : {Id}", updateEducationDto.Id);
            }
        }

        /// <summary>
        /// Deletes a education by ID.
        /// </summary>
        /// <param name="id">ID of the education to delete</param>
        /// <returns>Deleted education id if education exists; otherwise not found result.</returns>
        [HttpDelete("delete/{id}")]
        [HasPermission(Permission.Applicant_Delete)]
        public async Task<IActionResult> DeleteEducation(int id)
        {
            try
            {
                var result = await _educationService.DeleteEducationAsync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while deleting education : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Delete education request completed for educationId : {Id}", id);
            }
        }

        #endregion
    }
}