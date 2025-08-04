using JobPortal.API.Common;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.File;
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
                _logger.LogError("Exception occured while fetching all applicants : " + ex.Message);
                return BadRequest(ApiResponse<PaginatedResponse<ApplicantListDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all applicant request completed.");
            }
        }

        /// <summary>
        /// Get a applicant by their unique ID.
        /// </summary>
        /// <param name="id">Applicant ID.</param>
        /// <returns>Applicant details if found; otherwise not found result.</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetApplicantById(int id)
        {
            try
            {
                var result = await _applicantService.GetApplicantByIdAsync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<string>.FailResponse(result.Message));

                return Ok(ApiResponse<ApplicantDto>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while get applicant by id : " + ex.Message);
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get applicant by id request completed.");
            }
        }

        /// <summary>
        ///  Track applicant progress by their unique ID.
        /// </summary>
        /// <param name="id">Applican id</param>
        /// <returns>Applicant details if found; otherwise not found result.</returns>
        [HttpGet("track-applicant/{id}")]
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
                _logger.LogError("Exception occured while track applicant by id : " + ex.Message);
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
                _logger.LogError("Exception occured while link applicant to id : " + ex.Message);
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
                _logger.LogError("Exception occured while creating new applicant : " + ex.Message);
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
                _logger.LogError("Exception occured while updating existing applicant : " + ex.Message);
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
                _logger.LogError("Exception occured while deleting existing applicant : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Delete applicant profile request completed.");
            }
        }

        #endregion

        #region Resume endpoints

        /// <summary>
        /// Upload resume file
        /// </summary>
        /// <param name="resumeUploadDto">Upload resume</param>
        /// <returns>Upload resume file id</returns>
        [HttpPost("resume/upload")]
        public async Task<IActionResult> UploadResume([FromForm] FileUploadDto fileUploadDto)
        {
            try
            {
                var result = await _applicantService.UpdateResumeAsync(fileUploadDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while uploading resume file : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Upload resume request completed.");
            }
        }

        /// <summary>
        /// View resume file 
        /// </summary>
        /// <param name="applicantId">Applicant id</param>
        /// <returns>Resume file and filename in headers; otherwise return not found</returns>
        [HttpGet("resume/view/{applicantId}")]
        public async Task<IActionResult> ViewResume(int applicantId)
        {
            try
            {
                var result = await _applicantService.GetResumeFileAsync(applicantId);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<FileResponseDto>.FailResponse(result.Message));

                Response.Headers.Append("Content-Disposition", $"inline; fileName={result.Data.FileName}");
                return File(result.Data.Content, result.Data.ContentType);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while fetching resume file : " + ex.Message);
                return BadRequest(ApiResponse<FileResponseDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("View resume request completed.");
            }
        }

        /// <summary>
        /// Download resume
        /// </summary>
        /// <param name="applicantId">Applicant id</param>
        /// <returns>Downloads resume, get file name in header; otherwise return not found</returns>
        [HttpGet("resume/download/{applicantId}")]
        public async Task<IActionResult> DownloadResume(int applicantId)
        {
            try
            {
                var result = await _applicantService.GetResumeFileAsync(applicantId);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<FileResponseDto>.FailResponse(result.Message));

                Response.Headers.Append("Content-Disposition", $"attachment; fileName={result.Data.FileName}");
                return File(result.Data.Content, result.Data.ContentType);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while resume fetching file : " + ex.Message);
                return BadRequest(ApiResponse<FileResponseDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Download resume request completed.");
            }
        }

        #endregion

        #region Cover Letter Enpoints
        /// <summary>
        /// Upload CoverLetter file and view
        /// </summary>
        /// <param name="resumeUploadDto">Upload CoverLetter</param>
        /// <returns>Uploaded cover letter file id</returns>
        [HttpPost("coverletter/upload")]
        public async Task<IActionResult> UploadCoverLetter([FromForm] FileUploadDto fileUploadDto)
        {
            try
            {
                var result = await _applicantService.UpdateCoverLetterAsync(fileUploadDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while uploading CoverLetter file : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Upload CoverLetter request completed.");
            }
        }

        /// <summary>
        /// View Cover letter file 
        /// </summary>
        /// <param name="applicantId">Applicant id</param>
        /// <returns>Cover letter file and filename in headers; otherwise return not found</returns>
        [HttpGet("coverletter/view/{applicantId}")]
        public async Task<IActionResult> ViewCoverLetter(int applicantId)
        {
            try
            {
                var result = await _applicantService.GetCoverLetterFileAsync(applicantId);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<FileResponseDto>.FailResponse(result.Message));

                Response.Headers.Append("Content-Disposition", $"inline; fileName={result.Data.FileName}");
                return File(result.Data.Content, result.Data.ContentType);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while fetching CoverLetter file : " + ex.Message);
                return BadRequest(ApiResponse<FileResponseDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("View CoverLetter request completed.");
            }
        }

        /// <summary>
        /// Download Cover Letter
        /// </summary>
        /// <param name="applicantId">Applicant id</param>
        /// <returns>Downloads cover letter, get file name in header; otherwise return not found</returns>
        [HttpGet("coverletter/download/{applicantId}")]
        public async Task<IActionResult> DownloadCoverLetter(int applicantId)
        {
            try
            {
                var result = await _applicantService.GetCoverLetterFileAsync(applicantId);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<FileResponseDto>.FailResponse(result.Message));

                Response.Headers.Append("Content-Disposition", $"attachment; fileName={result.Data.FileName}");
                return File(result.Data.Content, result.Data.ContentType);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while fetching CoverLetter file : " + ex.Message);
                return BadRequest(ApiResponse<FileResponseDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Download CoverLetter request completed.");
            }
        }

        #endregion
    }
}