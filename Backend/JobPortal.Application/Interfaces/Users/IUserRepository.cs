using JobPortal.Application.DTOs.User;
using JobPortal.Domain.Entities.Users;

namespace JobPortal.Application.Interfaces.Users
{
    public interface IUserRepository
    {
        Task<(List<User>, int count)> GetAllAsync(UserFiltersDto userFiltersDto);
        Task<List<User>> GetUsersByRoleAsync(List<string> roleNames);
        Task<User> GetByUsernameAsync(string username);
        Task<User> GetByIdAsync(int id);
        Task<bool> IsRoleExistInUser(int id);
        Task AddAsync(User user);
        void Update(User user);
        void Delete(User user);
        void RemoveUserRoleMappingsAsync(int id);
    }
}