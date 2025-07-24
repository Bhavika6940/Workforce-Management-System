using JobPortal.API.Common;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.User;
using JobPortal.Application.Interfaces.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly IUserService _userService;

        public UserController(ILogger<UserController> logger, IUserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetAllUsers([FromQuery] UserFiltersDto userFiltersDto)
        {
            try
            {
                _logger.LogInformation("Received request to get all users");
                
                var result = await _userService.GetAllAsync(userFiltersDto);
                if(!result.IsSuccess)
                    return BadRequest(ApiResponse<PaginatedResponse<UserListDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<PaginatedResponse<UserListDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while fetch all users : " + ex.Message);
                return BadRequest(ApiResponse<PaginatedResponse<UserListDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all users request completed.");
            }
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetByUserId(int id)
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
                _logger.LogError("Exception occured while fetching user by id : " + ex.Message);
                return BadRequest(ApiResponse<UserDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get user by id request completed for user {id}", id);
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddUser([FromBody] CreateUserDto createUserDto)
        {
            try
            {
                var result = await _userService.AddUserAsync(createUserDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while creating new user : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Create user request completed for username : {Username}", createUserDto.Username);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto updateUserDto)
        {
            try
            {
                var result = await _userService.UpdateUserAsync(updateUserDto);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while updating user : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Update user request completed for userId : {Id}", updateUserDto.Id);
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var result = await _userService.DeleteUsersync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while deleting user : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Delete user request completed for userId : {Id}", id);
            }
        }
    }
}