using JobPortal.Application.Interfaces.Permissions;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly AppDBContext _dbContext;
        
        public PermissionRepository(AppDBContext dbContext) 
        {
            _dbContext = dbContext;
        }

        public async Task<List<string>> GetPermissionsAsync(int userId)
        {
            return await _dbContext.UserRoleMappings
                .Where(ur => ur.UserId == userId)
                .SelectMany(ur => ur.Role.RolePermissionMapping)
                .Where(rpm => rpm.IsActive && rpm.Permission.IsActive)
                .Select(rpm => rpm.Permission.Name)
                .Distinct()
                .ToListAsync();
        }
    }
}
