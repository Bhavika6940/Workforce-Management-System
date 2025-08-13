using JobPortal.Application.Interfaces.Roles;
using JobPortal.Domain.Entities.Roles;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDBContext _dbContext;
        
        public RoleRepository(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Role>> GetAllAsync()
        {
            return await _dbContext.Roles
                .Include(r => r.RolePermissionMapping)
                .ThenInclude(r => r.Permission)
                .ToListAsync();
        }

        public async Task<Role> GetByNameAsync(string name)
        {
            return await _dbContext.Roles.Include(r => r.RolePermissionMapping)
                .ThenInclude(r => r.Permission)
                .FirstOrDefaultAsync(r => r.Name == name);
        }

        public async Task<Role> GetByIdAsync(int id)
        {
            return await _dbContext.Roles
                .Include(r => r.RolePermissionMapping)
                .ThenInclude(r => r.Permission)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task AddAsync(Role Role)
        {
            await _dbContext.Roles.AddAsync(Role);
        }
        public void Update(Role Role)
        {
            _dbContext.Roles.Update(Role);
        }

        public void Delete(Role Role)
        {
            _dbContext.Roles.Update(Role);
        }
    }
}
