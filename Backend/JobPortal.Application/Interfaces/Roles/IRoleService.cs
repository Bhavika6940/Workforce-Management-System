using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Role;

namespace JobPortal.Application.Interfaces.Roles
{
    public interface IRoleService
    {
        Task<Result<List<RoleListDto>>> GetAllAsync();
        Task<Result<RoleDto>> GetByRoleIdAsync(int id);
        Task<Result<int>> AddRoleAsync(CreateRoleDto createRoleDto);
        Task<Result<int>> UpdateRoleAsync(UpdateRoleDto updateRoleDto);
        Task<Result<int>> DeleteRoleAsync(int roleId);
    }
}
