using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Auth;
using System.Threading.Tasks;


namespace JobPortal.Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<Result<LoginResponseDto>> LoginAsync(LoginDto loginDto);
        Task<Result<LoginResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto refreshTokenRequestDto);
        Task<Result<bool>> LogoutAsync();
        Task<Result<string>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto);
        Task<Result<string>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    }
}
