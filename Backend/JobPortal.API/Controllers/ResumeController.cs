using JobPortal.API.Common;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.Interfaces.Resumes;
using JobPortal.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// Handles resume-related operations such as download, upload and view resumes.
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ResumeController : ControllerBase
    {

        private readonly ILogger<ResumeController> _logger;
        private readonly IResumeService _resumeService;

        public ResumeController(ILogger<ResumeController> logger, IResumeService resumeService)
        {
            _logger = logger;
            _resumeService = resumeService;
        }

        #region Resume endpoints

        /// <summary>
        /// Upload resume file
        /// </summary>
        /// <param name="fileUploadDto">Upload resume</param>
        /// <returns>Upload resume file id</returns>
        [HttpPost("upload")]
        //[HasPermission(Permission.Resume_Upload)]
        public async Task<IActionResult> UploadResume([FromForm] FileUploadDto fileUploadDto)
        {
            try
            {
                var result = await _resumeService.UpdateResumeAsync(fileUploadDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while uploading resume file : " + ex.Message);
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
        [HttpGet("view/{applicantId}")]
        [HasPermission(Permission.Resume_View)]
        public async Task<IActionResult> ViewResume(int applicantId)
        {
            try
            {
                var result = await _resumeService.GetResumeFileAsync(applicantId);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<FileResponseDto>.FailResponse(result.Message));

                Response.Headers.Append("Content-Disposition", $"inline; fileName={result.Data.FileName}");
                return File(result.Data.Content, result.Data.ContentType);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching resume file : " + ex.Message);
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
        [HttpGet("download/{applicantId}")]
        [HasPermission(Permission.Resume_Download)]

        public async Task<IActionResult> DownloadResume(int applicantId)
        {
            try
            {
                var result = await _resumeService.GetResumeFileAsync(applicantId);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<FileResponseDto>.FailResponse(result.Message));

                Response.Headers.Append("Content-Disposition", $"attachment; fileName={result.Data.FileName}");
                return File(result.Data.Content, result.Data.ContentType);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while resume fetching file : " + ex.Message);
                return BadRequest(ApiResponse<FileResponseDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Download resume request completed.");
            }
        }

        #endregion
    }
}
