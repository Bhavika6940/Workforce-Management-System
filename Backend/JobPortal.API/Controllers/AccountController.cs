using JobPortal.API.Common;
using JobPortal.Application.DTOs.User;
using JobPortal.Application.Interfaces.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// This is used to show account settings like profile etc.
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AccountController : ControllerBase
    {
        private readonly ILogger<AccountController> _logger;
        private readonly IUserService _userService;

        public AccountController(ILogger<AccountController> logger, IUserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        /// <summary>
        /// Get a user profile by their unique ID.
        /// </summary>
        /// <param name="id">User ID.</param>
        /// <returns>User profile details if found; otherwise not found result.</returns>
        [HttpGet("user-profile/get/{id}")]
        public async Task<IActionResult> GetUserProfileById(int id)
        {
            try
            {
                var result = await _userService.GetByUserIdAsync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<UserDto>.FailResponse(result.Message));

                return Ok(ApiResponse<UserDto>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching user by id : " + ex.Message);
                return BadRequest(ApiResponse<UserDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get user profile by id request completed for user {id}", id);
            }
        }
    }
}
