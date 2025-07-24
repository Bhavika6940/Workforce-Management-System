using JobPortal.Application.Interfaces.Users;
using JobPortal.Domain.Entities.User;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDBContext _dbContext;

        public UserRepository(AppDBContext dbcontext) { 
            _dbContext = dbcontext;   
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            return await _dbContext.Users.Include(u => u.UserRoleMapping).ThenInclude(urm => urm.Role)
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await _dbContext.Users.Include(u => u.UserRoleMapping).ThenInclude(urm => urm.Role)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _dbContext.Users.Include(u => u.UserRoleMapping).ThenInclude(urm => urm.Role)
                .Where(u => u.IsActive == true)
                .ToListAsync();
        }

        public async Task AddAsync(User user)
        {
            await _dbContext.Users.AddAsync(user);
        }

        public async Task UpdateAsync(User user)
        {
            _dbContext.Users.Update(user);
        }

        public async Task DeleteAsync(User user)
        {
            var userRoles = _dbContext.UserRoleMappings.Where(urm => urm.UserId == user.Id);
            _dbContext.UserRoleMappings.RemoveRange(userRoles);
            _dbContext.Users.Remove(user);
        }

        public async Task RemoveUserRoleMappingsAsync (int userId)
        {
            var userRoles = _dbContext.UserRoleMappings.Where(urm => urm.UserId == userId);
            _dbContext.UserRoleMappings.RemoveRange(userRoles);
        }
    }
}