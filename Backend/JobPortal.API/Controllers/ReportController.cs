using JobPortal.API.Common;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Reports;
using JobPortal.Application.Interfaces.Reports;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    [EnableCors("_allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private ILogger<ReportController> _logger;
        private IReportService _reportService;

        public ReportController(ILogger<ReportController> logger, IReportService reportService)
        {
            _logger = logger;
            _reportService = reportService;
        }

        [HttpGet("get/open-positions")]
        public async Task<IActionResult> GetOpenPositionsReport()
        {
            try
            {
                _logger.LogInformation("Received request to get all open jobs");

                var result = await _reportService.GenerateOpenJobPositionsExcelAsync();
                if (!result.IsSuccess)
                   return BadRequest(ApiResponse<List<OpenJobPositionReportDto>>.FailResponse(result.Message));

                Response.Headers.Append("Content-Disposition", $"attachment; fileName={result.Data.FileName}");
                return File(result.Data.Content, result.Data.ContentType, result.Data.FileName);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while fetching all open jobs : " + ex.Message);
                return BadRequest(ApiResponse<List<OpenJobPositionReportDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all open jobs request completed.");
            }
        }

        [HttpGet("hired-candidates")]
        public async Task<IActionResult> GetHiredCandidatesReport()
        {
            throw new NotImplementedException();
        }

        [HttpGet("pending-interviews")]
        public async Task<IActionResult> GetPendingInterviewsReport()
        {
            throw new NotImplementedException();
        }
    }
}
