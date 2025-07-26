using JobPortal.API.Common;
using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.Interfaces.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    [EnableCors("_allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;
        private readonly IAuthService _authService;

        public AuthController(ILogger<AuthController> logger,IAuthService authService) 
        {
            _logger = logger;
            _authService = authService;
        }

        #region Authentication Endpoints

        /// <summary>
        /// Authenticates the user and return a JWT access token.
        /// </summary>
        /// <param name="loginDto">The login credentials username and password.</param>
        /// <returns>
        /// Generate a JWT token if authentication is successful; otherwise unauthorized result.
        /// </returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                _logger.LogInformation("Received login user request from username : {Username}", loginDto.Username);
 
                var result = await _authService.LoginAsync(loginDto);
                if(!result.IsSuccess)
                    return Unauthorized(ApiResponse<LoginResponseDto>.FailResponse(result.Message));

                return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while login attempt for user : " + loginDto.Username);
                return BadRequest(ApiResponse<LoginResponseDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Login attempt completed for user: {Username}", loginDto.Username);
            }
        }

        /// <summary>
        /// Logs the user out and revokes the current referesh token.
        /// </summary>
        /// <returns>Status indicating successful logout.</returns>
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            try
            {
                return Ok(ApiResponse<string>.SuccessResponse("User Logged Out Successfully..!!!"));
            }
            catch (Exception ex) 
            {
                _logger.LogError("Exception occured while logout attempt");
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("logout method called..");
            }
        }

        /// <summary>
        /// Sets a new password of the user.
        /// </summary>
        /// <param name="resetPasswordDto">The username and new password data</param>
        /// <returns>Returns id the existing user if found; otherwise not found.</returns>
        [HttpPost("reset-password")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPasswordDto)
        {
            try
            {
                _logger.LogInformation("Received reset pasword request from username : {Username}", resetPasswordDto.Username);

                var result = await _authService.ResetPasswordAsync(resetPasswordDto);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while resset passowrd attempt for user : " + resetPasswordDto.Username);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("reset password attempt completed for user: {Username}", resetPasswordDto.Username);
            }
        }

        #endregion
    }
}