using JobPortal.API.Common;
using JobPortal.Application.DTOs.Reports;
using JobPortal.Application.Interfaces.Reports;
using JobPortal.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// Handles report-related operations to generate reports in excel.
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportController : ControllerBase
    {
        private ILogger<ReportController> _logger;
        private IReportService _reportService;

        public ReportController(ILogger<ReportController> logger, IReportService reportService)
        {
            _logger = logger;
            _reportService = reportService;
        }

        #region Report Endpoints

        /// <summary>
        /// Get all job open position report in excel
        /// </summary>
        /// <returns>Excel file of all job open positions</returns>
        [HttpGet("get/open-positions")]
        [HasPermission(Permission.Report_ViewOpenPosition)]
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
                _logger.LogError("Exception occurred while fetching all open jobs : " + ex.Message);
                return BadRequest(ApiResponse<List<OpenJobPositionReportDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all open jobs request completed.");
            }
        }

        #endregion
    }
}
