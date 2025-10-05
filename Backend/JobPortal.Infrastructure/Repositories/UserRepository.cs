using JobPortal.Application.DTOs.User;
using JobPortal.Application.Interfaces.Users;
using JobPortal.Domain.Entities.Users;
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

        
        public async Task<List<User>> GetUsersByRoleAsync(List<string> roleNames)
        {
            var query = await _dbContext.UserRoleMappings
             .Where(urm => roleNames.Contains(urm.Role.Name) && urm.User.IsActive)
             .Select(ur => ur.User)
             .Distinct()
             .ToListAsync();
            return query;
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await _dbContext.Users.Include(u => u.UserRoleMapping).ThenInclude(urm => urm.Role)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> IsRoleExistInUser(int id)
        {
            return await _dbContext.UserRoleMappings
            .AnyAsync(ajm => ajm.RoleId == id);
        }

        public async Task<(List<User>, int count)> GetAllAsync(UserFiltersDto userFiltersDto)
        {
            var query = _dbContext.Users.Include(u => u.UserRoleMapping).ThenInclude(urm => urm.Role)
                .AsQueryable();

            //Filtering users
            if (!string.IsNullOrWhiteSpace(userFiltersDto.SearchTerm))
            {
                var search = userFiltersDto.SearchTerm.ToLower();
                query = query.Where(u =>
                 u.FirstName.ToLower().Contains(search) ||
                 u.LastName.ToLower().Contains(search) ||
                 u.Email.ToLower().Contains(search)
                );
            }

            //Sorting users
            bool isDesc = userFiltersDto.SortDirection?.ToLower() == "desc";
            query = userFiltersDto.SortBy?.ToLower() switch
            {
                "id" => isDesc ? query.OrderByDescending(u => u.Id) : query.OrderBy(u => u.Id),
                _ => isDesc ? query.OrderByDescending(u => u.FirstName) : query.OrderBy(u => u.FirstName),
            };

            //Total count before pagination
            int totalCount = await query.CountAsync();

            //Pagination
            var users = await query
                .Skip((userFiltersDto.PageNumber - 1) * userFiltersDto.PageSize)
                .Take(userFiltersDto.PageSize)
                .ToListAsync();

            return (users,  totalCount);
        }

        public async Task AddAsync(User user)
        {
            await _dbContext.Users.AddAsync(user);
        }

        public void Update(User user)
        {
            _dbContext.Users.Update(user);
        }

        public void Delete(User user)
        {
            _dbContext.Users.Update(user);
        }

        public void RemoveUserRoleMappingsAsync (int userId)
        {
            var userRoles = _dbContext.UserRoleMappings.Where(urm => urm.UserId == userId);
            _dbContext.UserRoleMappings.RemoveRange(userRoles);
        }
    }
}