using JobPortal.Application.DTOs.Common;
using JobPortal.Application.DTOs.User;
using JobPortal.Application.Interfaces.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            
            try
            {
                var users = await _userService.GetAllAsync();
                return Ok(ApiResponse<IEnumerable<UserListDto>>.SuccessResponse(users, "Users retrieved successfully..!!!"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByUserId(int id)
        {

            try
            {
                var user = await _userService.GetByUserIdAsync(id);
                return Ok(ApiResponse<UserDto>.SuccessResponse(user, "User retrieved successfully..!!!"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] CreateUserDto createUserDto)
        {
            try
            {
                await _userService.AddUserAsync(createUserDto);
                return Ok(ApiResponse<string>.SuccessResponse(null, "User added successfully.."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto updateUserDto)
        {
            try
            {
                await _userService.UpdateUserAsync(updateUserDto);
                return Ok(ApiResponse<string>.SuccessResponse(null, "User updated successfully.."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                await _userService.DeleteUsersync(id);
                return Ok(ApiResponse<string>.SuccessResponse(null, "User deleted successfully.."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }
    }
}