using JobPortal.API.Common;
using JobPortal.Application.DTOs.Role;
using JobPortal.Application.Interfaces.Roles;
using JobPortal.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// Handles role-related operations such as creating, updating, deleting and retrieving roles.
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RoleController : Controller
    {
        private readonly ILogger<RoleController> _logger;
        private readonly IRoleService _roleService;

        public RoleController(ILogger<RoleController> logger, IRoleService roleService)
        {
            _logger = logger;
            _roleService = roleService;
        }

        #region Roles Endpoints

        /// <summary>
        /// Get a list of roles and permissions. 
        /// </summary>
        /// <returns>A list of roles and permissions.</returns>
        [HttpGet("get")]
        [HasPermission(Permission.Role_ViewAll)]
        public async Task<IActionResult> GetAllRolesWithPermissions()
        {
            try
            {
                _logger.LogInformation("Received request to get all roles with permission");

                var result = await _roleService.GetAllAsync();
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<List<RoleListDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<List<RoleListDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching all roles with permission : " + ex.Message);
                return BadRequest(ApiResponse<List<RoleListDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all roles with permission request completed.");
            }
        }

        /// <summary>
        /// Get a role by their unique ID.
        /// </summary>
        /// <param name="id">Role ID.</param>
        /// <returns>Role details if found; otherwise not found result.</returns>
        [HttpGet("get/{id}")]
        [HasPermission(Permission.Role_View)]
        public async Task<IActionResult> GetByRoleIdWithPermissions(int id)
        {
            try
            {
                var result = await _roleService.GetByRoleIdAsync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<RoleDto>.FailResponse(result.Message));

                return Ok(ApiResponse<RoleDto>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching role by id with permission : " + ex.Message);
                return BadRequest(ApiResponse<RoleDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get role by id request completed for role {id} with permission", id);
            }
        }

        /// <summary>
        /// Create a new role.
        /// </summary>
        /// <param name="createRoleDto">Role data to create.</param>
        /// <returns>Created role id.</returns>
        [HttpPost("add")]
        [HasPermission(Permission.Role_Create)]
        public async Task<IActionResult> AddRoleWithPermission([FromBody] CreateRoleDto createRoleDto)
        {
            try
            {
                var result = await _roleService.AddRoleAsync(createRoleDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while creating new role : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Create role request completed for name : {name}", createRoleDto.Name);
            }
        }

        /// <summary>
        /// Updates an existing role.
        /// </summary>
        /// <param name="updateRoleDto">Updated role data</param>
        /// <returns>Updated role id if user exits; otherwise not found result.</returns>
        [HttpPut("update")]
        [HasPermission(Permission.Role_Update)]
        public async Task<IActionResult> UpdateRoleAndPermission([FromBody] UpdateRoleDto updateRoleDto)
        {
            try
            {
                var result = await _roleService.UpdateRoleAsync(updateRoleDto);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while updating role : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Update role request completed for roleId : {Id}", updateRoleDto.Id);
            }
        }

        /// <summary>
        /// Deletes a role by ID.
        /// </summary>
        /// <param name="id">ID of the role to delete</param>
        /// <returns>Deleted role id if role exists; otherwise not found result.</returns>
        [HttpDelete("delete/{id}")]
        [HasPermission(Permission.Role_Delete)]
        public async Task<IActionResult> DeleteRoleAndPermission(int id)
        {
            try
            {
                var result = await _roleService.DeleteRoleAsync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while deleting role  : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Delete role request completed for role Id : {Id}", id);
            }
        }

        #endregion

    }
}
