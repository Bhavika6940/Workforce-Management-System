using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Role;
using JobPortal.Application.Interfaces.Roles;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Entities.Roles;
using Microsoft.Extensions.Logging;

namespace JobPortal.Application.Services
{
    public class RoleService : IRoleService
    {

        private readonly ILogger<RoleService> _logger;
        private readonly IUserContextService _userContext;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public RoleService(ILogger<RoleService> logger, IUserContextService userContext, IUnitOfWork uow, IMapper mapper)
        {
            _logger = logger;
            _userContext = userContext;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<Result<List<RoleListDto>>> GetAllAsync()
        {
            _logger.LogInformation("Get all roles called.");
            var roles = await _uow.Roles.GetAllAsync();
            if(roles == null)
            {
                _logger.LogWarning("Roles not found for get all method.");
                return Result<List<RoleListDto>>.Fail("Roles not found.");
            }

            var result = _mapper.Map<List<RoleListDto>>(roles);
            return Result<List<RoleListDto>>.Success(result, "Role by role id retrieved successfully.");
        }

        public async Task<Result<RoleDto>> GetByRoleIdAsync(int id)
        {
            var roles = await _uow.Roles.GetByIdAsync(id);
            if (roles == null)
            {
                _logger.LogWarning("Role not found in GetByRoleId with id : {id}", id);
                return Result<RoleDto>.Fail("Role not found");
            }

            //Map roles with id and name
            var result = _mapper.Map<RoleDto>(roles);
            return Result<RoleDto>.Success(result, "Role by role id retrieved successfully.");
        }

        public async Task<Result<int>> AddRoleAsync(CreateRoleDto createRoleDto)
        {
            var existingRole = await _uow.Roles.GetByNameAsync(createRoleDto.Name);
            if (existingRole != null)
            {
                _logger.LogWarning("Role already exist with name : {name}", createRoleDto.Name);
                return Result<int>.Fail("Role already exist.");
            }

            //Add current user details
            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;
            var role = _mapper.Map<Role>(createRoleDto);
            role.CreatedBy = currentUserId;
            role.ModifiedBy = currentUserId;

            var rolePermissionMappings = createRoleDto.PermissionIds.Select(
            pid => new RolePermissionMapping
            {
                RoleId = role.Id,
                PermissionId = pid,
                CreatedBy = currentUserId,
                CreatedOn = date,
                ModifiedBy = currentUserId,
                ModifiedOn = date,
                IsActive = true
            }).ToList();

            role.RolePermissionMapping = rolePermissionMappings;
            await _uow.Roles.AddAsync(role);
            await _uow.SaveChangesAsync();

            return Result<int>.Success(role.Id, "Role added successfully.");
        }

        public async Task<Result<int>> UpdateRoleAsync(UpdateRoleDto updateRoleDto)
        {
            var role = await _uow.Roles.GetByIdAsync(updateRoleDto.Id);
            if (role == null)
            {
                _logger.LogWarning("Role not exist with role id.");
                return Result<int>.Fail("Role not exist with role id.");
            }

            //Map role and add current user details 
            _mapper.Map(updateRoleDto, role);
            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;

            role.ModifiedBy = currentUserId;
            role.ModifiedOn = date;
            if (updateRoleDto.Permissions != null)
            {
                foreach (var permissionDto in updateRoleDto.Permissions)
                {
                    var mapping = role.RolePermissionMapping.
                        FirstOrDefault(rpm => rpm.PermissionId == permissionDto.PermissionId);

                    if(mapping != null)
                    {
                        mapping.IsActive = permissionDto.IsActive;
                        mapping.ModifiedBy = currentUserId;
                        mapping.ModifiedOn = date;
                    }
                }
            }

            _uow.Roles.Update(role);
            await _uow.SaveChangesAsync();

            return Result<int>.Success(role.Id, "Role updated successfully.");
        }
        public async Task<Result<int>> DeleteRoleAsync(int roleId)
        {
            //Check role exist in roles with id
            var role = await _uow.Roles.GetByIdAsync(roleId);
            if (role == null)
            {
                _logger.LogWarning("Role not exist with role id.");
                return Result<int>.Fail("Role not exist with role id.");
            }

            //cehck if role mapping exist for any user
            var isRoleExistInUser = await _uow.Users.IsRoleExistInUser(roleId);
            if (isRoleExistInUser)
            {
                _logger.LogWarning("Cannot delete this role as user is already present with this role.");
                return Result<int>.Fail("Cannot delete this role as user is already present with this role.");
            }

            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;
            role.ModifiedBy = currentUserId;
            role.ModifiedOn = date;
            role.IsDeleted = true;
            var permissionMappings = role.RolePermissionMapping;

            if (permissionMappings != null)
            {
                foreach (var permission in permissionMappings)
                {
                    var mapping = role.RolePermissionMapping.
                        FirstOrDefault(rpm => rpm.PermissionId == permission.PermissionId);

                    if (mapping != null)
                    {
                        mapping.IsDeleted = true;
                        mapping.ModifiedBy = currentUserId;
                        mapping.ModifiedOn = date;
                    }
                }
            }

            _uow.Roles.Delete(role);
            await _uow.SaveChangesAsync();

            return Result<int>.Success(role.Id, "Role deleted successfully.");
        }
    }
}
