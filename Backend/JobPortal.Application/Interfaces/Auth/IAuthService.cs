using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Auth;


namespace JobPortal.Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<Result<LoginResponseDto>> LoginAsync(LoginDto loginDto);
        Task<Result<LoginResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto refreshTokenRequestDto);
        Task<Result<bool>> LogoutAsync();
        Task<Result<int>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    }
}
