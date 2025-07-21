using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.DTOs.User;

namespace JobPortal.Application.Interfaces.Users
{
    public interface IUserService
    {
        Task<IEnumerable<UserListDto>> GetAllAsync();
        Task<UserDto> GetByUsernameAsync(string username);
        Task<UserDto> GetByUserIdAsync(int id);
        Task AddUserAsync(CreateUserDto createUserDto);
        Task UpdateUserAsync(UpdateUserDto updateUserDto);
        Task DeleteUsersync(int userId);
    }
}
