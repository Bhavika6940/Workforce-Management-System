using JobPortal.API.Common;
using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.Interfaces.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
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

        [HttpPost("reset-password")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPasswordDto)
        {
            try
            {
                _logger.LogInformation("Received reset pasword request from username : {Username}", resetPasswordDto.Username);

                var result = await _authService.ResetPasswordAsync(resetPasswordDto);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<string>.FailResponse(result.Message));

                return Ok(ApiResponse<string>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while resset passowrd attempt for user : " + resetPasswordDto.Username);
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("reset password attempt completed for user: {Username}", resetPasswordDto.Username);
            }
        }
    }
}