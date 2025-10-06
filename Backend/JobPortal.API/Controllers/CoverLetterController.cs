using JobPortal.API.Common;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.Interfaces.CoverLetters;
using JobPortal.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// Handles coverletter-related operations such as download, upload and view cover letters.
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CoverLetterController : ControllerBase
    {
        private readonly ILogger<CoverLetterController> _logger;
        private readonly ICoverLetterService _coverLetterService;

        public CoverLetterController(ILogger<CoverLetterController> logger, ICoverLetterService coverLetterService)
        {
            _logger = logger;
            _coverLetterService = coverLetterService;
        }

        #region Cover Letter Enpoints

        /// <summary>
        /// Upload CoverLetter file and view
        /// </summary>
        /// <param name="fileUploadDto">Upload CoverLetter</param>
        /// <returns>Uploaded cover letter file id</returns>
        [HttpPost("upload")]
        //[HasPermission(Permission.CoverLetter_Upload)]

        public async Task<IActionResult> UploadCoverLetter([FromForm] FileUploadDto fileUploadDto)
        {
            try
            {
                var result = await _coverLetterService.UpdateCoverLetterAsync(fileUploadDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while uploading CoverLetter file : " + ex.Message);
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
        [HttpGet("view/{applicantId}")]
        [HasPermission(Permission.CoverLetter_View)]
        public async Task<IActionResult> ViewCoverLetter(int applicantId)
        {
            try
            {
                var result = await _coverLetterService.GetCoverLetterFileAsync(applicantId);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<FileResponseDto>.FailResponse(result.Message));

                Response.Headers.Append("Content-Disposition", $"inline; fileName={result.Data.FileName}");
                return File(result.Data.Content, result.Data.ContentType);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching CoverLetter file : " + ex.Message);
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
        [HttpGet("download/{applicantId}")]
        [HasPermission(Permission.CoverLetter_Download)]
        public async Task<IActionResult> DownloadCoverLetter(int applicantId)
        {
            try
            {
                var result = await _coverLetterService.GetCoverLetterFileAsync(applicantId);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<FileResponseDto>.FailResponse(result.Message));

                Response.Headers.Append("Content-Disposition", $"attachment; fileName={result.Data.FileName}");
                return File(result.Data.Content, result.Data.ContentType);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching CoverLetter file : " + ex.Message);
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
