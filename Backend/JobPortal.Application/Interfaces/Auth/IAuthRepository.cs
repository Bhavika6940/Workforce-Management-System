using JobPortal.Domain.Entities.Users;

namespace JobPortal.Application.Interfaces.Auth
{
    public interface IAuthRepository
    {
        Task<User> GetByUsernameAsync(string username);
        Task UpdateAsync(User user);
    }
}
