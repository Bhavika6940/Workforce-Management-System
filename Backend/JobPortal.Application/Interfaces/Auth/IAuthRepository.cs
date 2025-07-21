using JobPortal.Domain.Entities.User;

namespace JobPortal.Application.Interfaces.Auth
{
    public interface IAuthRepository
    {
        Task<User> GetByUsernameAsync(string username);
        Task UpdateAsync(User user);
    }
}
