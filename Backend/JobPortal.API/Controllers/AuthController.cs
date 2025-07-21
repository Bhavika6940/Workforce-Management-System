using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.DTOs.Common;
using JobPortal.Application.Interfaces.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JobPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService) { 
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                var result = await _authService.LoginAsync(loginDto);
                return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(result, "Login Successfull."));
            }
            catch (Exception ex)
            {
                return Unauthorized(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            try
            {
                return Ok(ApiResponse<string>.SuccessResponse(null, "User Logged Out Successfully..!!!"));
            }
            catch (Exception ex) 
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [HttpPost("reset-password")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPasswordDto)
        {
            try
            {
                await _authService.ResetPasswordAsync(resetPasswordDto);
                return Ok(ApiResponse<string>.SuccessResponse(null, "Password Updated Successfully..!!!"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }
    }
}