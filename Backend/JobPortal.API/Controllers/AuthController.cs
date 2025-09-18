using JobPortal.API.Common;
using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.Interfaces.Auth;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// Handles authentication-related operations such as login, logout, refresh token and reset-password.
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;
        private readonly IAuthService _authService;

        public AuthController(ILogger<AuthController> logger, IAuthService authService)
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
                if (!result.IsSuccess)
                    return Unauthorized(ApiResponse<LoginResponseDto>.FailResponse(result.Message));

                return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while login attempt for user : " + ex.Message);
                return BadRequest(ApiResponse<LoginResponseDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Login attempt completed for user: {Username}", loginDto.Username);
            }
        }

        /// <summary>
        /// Refresh jwt token of user
        /// </summary>
        /// <param name="refreshTokenRequestDto">Refresh token</param>
        /// <returns>Jwt refreshed token</returns>
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequestDto refreshTokenRequestDto)
        {
            try
            {
                _logger.LogInformation("Received request token request.");

                var result = await _authService.RefreshTokenAsync(refreshTokenRequestDto);
                if (!result.IsSuccess)
                    return Unauthorized(ApiResponse<LoginResponseDto>.FailResponse(result.Message));

                return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while refresh token attempt : " + ex.Message);
                return BadRequest(ApiResponse<LoginResponseDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Refresh token attempt completed");
            }
        }


        /// <summary>
        /// Logs the user out and revokes the current refresh token
        /// </summary>
        /// <returns>Status indicating successful logout.</returns>
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var result = await _authService.LogoutAsync();
                if (!result.IsSuccess)
                    return Unauthorized(ApiResponse<bool>.FailResponse(result.Message));

                return Ok(ApiResponse<bool>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while logout attempt.");
                return BadRequest(ApiResponse<bool>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("logout method called..");
            }
        }

        /// <summary>
        /// Sends a email to add new password 
        /// </summary>
        /// <param name="forgotPasswordDto">Username and Email</param>
        /// <returns>Status and email of success or failure</returns>
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto forgotPasswordDto)
        {
            try
            {
                _logger.LogInformation("Received forgot password request from username : {Username}", forgotPasswordDto.Username);

                var result = await _authService.ForgotPasswordAsync(forgotPasswordDto);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<string>.FailResponse(result.Message));

                return Ok(ApiResponse<string>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while forgot password attempt : " + ex.Message);
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("forgot password attempt completed for user: {Username}", forgotPasswordDto.Username);
            }
        }

        /// <summary>
        /// Sets a new password of the user.
        /// </summary>
        /// <param name="resetPasswordDto">The username and new password data</param>
        /// <returns>Returns id the existing user if found; otherwise not found.</returns>
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPasswordDto)
        {
            try
            {
                _logger.LogInformation("Received reset password request from token : {Token}", resetPasswordDto.Token);

                var result = await _authService.ResetPasswordAsync(resetPasswordDto);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<string>.FailResponse(result.Message));

                return Ok(ApiResponse<string>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while reset password attempt : " + ex.Message);
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("reset password attempt completed for token: {Token}", resetPasswordDto.Token);
            }
        }

        #endregion
    }
}