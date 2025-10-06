using JobPortal.Application.Common;

namespace JobPortal.Application.Interfaces.Auth
{
    public interface IEmailService
    {
        Task<Result<string>> SendResetPasswordEmailAsync(string email, string token);
    }
}
