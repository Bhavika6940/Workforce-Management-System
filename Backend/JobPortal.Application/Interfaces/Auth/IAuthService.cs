using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.DTOs.Common;
using JobPortal.Application.DTOs.User;

namespace JobPortal.Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
        Task LogoutAsync();
        Task ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    }
}
