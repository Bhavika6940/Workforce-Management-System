using JobPortal.Application.Interfaces.Auth;
using JobPortal.Domain.Entities.Users;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Application.Services
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDBContext _dbContext;
        public AuthRepository(AppDBContext dbContext) 
        {
            _dbContext = dbContext;
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            return await _dbContext.Users.Include(u => u.UserRoleMapping).ThenInclude(urm => urm.Role)
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task UpdateAsync(User user)
        {
            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync();
        }
    }
}
