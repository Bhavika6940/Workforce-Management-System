using JobPortal.Application.Common;
using JobPortal.Application.DTOs.User;

namespace JobPortal.Application.Interfaces.Users
{
    public interface IUserService
    {
        Task<Result<PaginatedResponse<UserListDto>>> GetAllFilterAsync(UserFiltersDto userFiltersDto);
        Task<Result<List<GetAllUsersDto>>> GetUsersByRoleAsync(List<string> roleNames);
        Task<Result<UserDto>> GetByUsernameAsync(string username);
        Task<Result<UserDto>> GetByUserIdAsync(int id);
        Task<Result<int>> AddUserAsync(CreateUserDto createUserDto);
        Task<Result<int>> UpdateUserAsync(UpdateUserDto updateUserDto);
        Task<Result<int>> DeleteUserAsync(int userId);
    }
}
