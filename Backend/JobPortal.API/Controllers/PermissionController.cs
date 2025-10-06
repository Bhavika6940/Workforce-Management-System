using JobPortal.API.Common;
using JobPortal.Application.DTOs.Role;
using JobPortal.Application.Interfaces.Permissions;
using JobPortal.Application.Interfaces.Roles;
using JobPortal.Application.Interfaces.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// Handles permission-related operations such as get permissions.
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PermissionController : ControllerBase
    {
        private readonly ILogger<PermissionController> _logger;
        private readonly IPermissionService _permissionService;
        private readonly IUserContextService _userContextService;

        public PermissionController(ILogger<PermissionController> logger, IPermissionService permissionService, IUserContextService userContextService)
        {
            _logger = logger;
            _permissionService = permissionService;
            _userContextService = userContextService;
        }

        #region Permission Endpoints

        /// <summary>
        /// Get a list of permissions of particular user. 
        /// </summary>
        /// <returns>A list of permissions.</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetPermissions()
        {
            try
            {
                _logger.LogInformation("Received request to get all roles with permission");
                var userId = _userContextService.GetCurrentUserId();
                var result = await _permissionService.GetUserPermissionsAsync(userId);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<List<string>>.FailResponse(result.Message));

                return Ok(ApiResponse<List<string>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching all roles with permission : " + ex.Message);
                return BadRequest(ApiResponse<List<string>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all roles with permission request completed.");
            }
        }

        #endregion
    }
}
