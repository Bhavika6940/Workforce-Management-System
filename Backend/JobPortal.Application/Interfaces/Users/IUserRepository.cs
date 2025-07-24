using JobPortal.Application.DTOs.User;
using JobPortal.Domain.Entities.User;

namespace JobPortal.Application.Interfaces.Users
{
    public interface IUserRepository
    {
        Task<User> GetByUsernameAsync(string username);
        Task<User> GetByIdAsync(int id);
        Task<(List<User>, int count)> GetAllAsync(UserFiltersDto userFiltersDto);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(User user);
        Task RemoveUserRoleMappingsAsync(int id);
    }
}