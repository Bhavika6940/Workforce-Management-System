using JobPortal.API.Common;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.User;
using JobPortal.Application.Interfaces.Users;
using JobPortal.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// Handles user-related operations such as creating, updating, deleting and retrieving users.
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly IUserService _userService;
    
        public UserController(ILogger<UserController> logger, IUserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        #region User Endpoints

        /// <summary>
        /// Get a paginated, sortable and searchable list of users. 
        /// </summary>
        /// <param name="userFiltersDto">Pagination, sorting and search parameters.</param>
        /// <returns>A paginated list of users with metadata.</returns>
        [HttpGet("get")]
        [HasPermission(Permission.User_ViewAll)]
        public async Task<IActionResult> GetAllFilterUsers([FromQuery] UserFiltersDto userFiltersDto)
        {
            try
            {
                _logger.LogInformation("Received request to get all users");
                
                var result = await _userService.GetAllFilterAsync(userFiltersDto);
                if(!result.IsSuccess)
                    return BadRequest(ApiResponse<PaginatedResponse<UserListDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<PaginatedResponse<UserListDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching all users : " + ex.Message);
                return BadRequest(ApiResponse<PaginatedResponse<UserListDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all users request completed.");
            }
        }

        /// <summary>
        /// Get all users by roles.
        /// </summary>
        /// <param name="roleNames">Role names to get all users.</param>
        /// <returns>Users by role names if found; otherwise not found result.</returns>
        [HttpGet("get/by-roles")]
        public async Task<IActionResult> GetUsersByRoles([FromQuery] List<string> roleNames)
        {
            try
            {
                var result = await _userService.GetUsersByRoleAsync(roleNames);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<List<GetAllUsersDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<List<GetAllUsersDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetch all users: " + ex.Message);
                return BadRequest(ApiResponse<List<GetAllUsersDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all users request completed.");
            }
        }

        /// <summary>
        /// Get a user by their unique ID.
        /// </summary>
        /// <param name="id">User ID.</param>
        /// <returns>User details if found; otherwise not found result.</returns>
        [HttpGet("get/{id}")]
        [HasPermission(Permission.User_View)]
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
                _logger.LogError("Exception occurred while fetching user by id : " + ex.Message);
                return BadRequest(ApiResponse<UserDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get user by id request completed for user {id}", id);
            }
        }

        /// <summary>
        /// Create a new user.
        /// </summary>
        /// <param name="createUserDto">User data to create.</param>
        /// <returns>Created user id.</returns>
        [HttpPost("add")]
        [HasPermission(Permission.User_Create)]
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
                _logger.LogError("Exception occurred while creating new user : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Create user request completed for username : {Username}", createUserDto.Username);
            }
        }

        /// <summary>
        /// Updates an existing user.
        /// </summary>
        /// <param name="updateUserDto">Updated user data</param>
        /// <returns>Updated user id if user exits; otherwise not found result.</returns>
        [HttpPut("update")]
        [HasPermission(Permission.User_Edit)]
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
                _logger.LogError("Exception occurred while updating user : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Update user request completed for userId : {Id}", updateUserDto.Id);
            }
        }

        /// <summary>
        /// Deletes a user by ID.
        /// </summary>
        /// <param name="id">ID of the user to delete</param>
        /// <returns>Deleted user id if user exists; otherwise not found result.</returns>
        [HttpDelete("delete/{id}")]
        [HasPermission(Permission.User_Delete)]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var result = await _userService.DeleteUserAsync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while deleting user : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Delete user request completed for userId : {Id}", id);
            }
        }

        #endregion
    }
}