using JobPortal.API.Common;
using JobPortal.Application.DTOs.Dashboard;
using JobPortal.Application.DTOs.File;
using JobPortal.Application.Interfaces.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// This is used to show dashboard for different roles
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly ILogger<DashboardController> _logger;
        private readonly IDashboardService _dashboardService;

        public DashboardController(ILogger<DashboardController> logger, IDashboardService dashboardService)
        {
            _logger = logger;
            _dashboardService = dashboardService;
        }

        /// <summary>
        /// Get a dashboard data for role and user
        /// </summary>
        /// <returns>Dashboard data of the role and user</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetDashboard() 
        {
            try
            {
                var result = await _dashboardService.GetDashboardAsync();
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<DashboardDto>.FailResponse(result.Message));

                return Ok(ApiResponse<DashboardDto>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching dashboard data : " + ex.Message);
                return BadRequest(ApiResponse<DashboardDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Dashboard data request completed.");
            }
        }
    }
}
