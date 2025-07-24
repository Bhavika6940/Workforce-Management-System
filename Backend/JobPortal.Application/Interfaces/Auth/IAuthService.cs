using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Auth;


namespace JobPortal.Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<Result<LoginResponseDto>> LoginAsync(LoginDto loginDto);
        Task<Result<string>> LogoutAsync();
        Task<Result<string>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    }
}
