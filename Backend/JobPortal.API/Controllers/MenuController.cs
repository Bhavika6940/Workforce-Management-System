using JobPortal.API.Common;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Applicant;
using JobPortal.Application.DTOs.Menus;
using JobPortal.Application.Interfaces.Menus;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// Handles menu-related operations such as retrieving menu lists.
    /// </summary>
    [EnableCors("_allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class MenuController : ControllerBase
    {
        private readonly ILogger<MenuController> _logger;
        private readonly IMenuService _menuService;

        public MenuController(ILogger<MenuController> logger, IMenuService menuService)
        {
            _logger = logger;
            _menuService = menuService;
        }

        #region Menu Endpoints

        /// <summary>
        /// Get all Menus 
        /// </summary>
        /// <returns>List of all menus with sort order</returns>
        [HttpGet("get")]
        [Authorize]
        public async Task<IActionResult> GetMenus()
        {
            try
            {
                _logger.LogInformation("Received request to get all menus");

                var result = await _menuService.GetUserMenuAsync();
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<List<MenuDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<List<MenuDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception while fetching all menus : " + ex.Message);
                return BadRequest(ApiResponse<List<MenuDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all menus request completed.");
            }
        }

        #endregion
    }
}
