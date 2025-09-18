using JobPortal.Domain.Entities.Tokens;

namespace JobPortal.Application.Interfaces.Auth
{
    public interface IPasswordResetTokenRepository
    {
        Task CreateAsync(PasswordResetToken token);
        Task<PasswordResetToken?> GetValidTokenAsync(string token);
        void MarkAsUsedAsync(PasswordResetToken token);
    }
}