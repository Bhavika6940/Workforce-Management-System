using JobPortal.Domain.Entities.RefreshToken;

namespace JobPortal.Application.Interfaces.Auth
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken> GetByRefreshTokenAsync(string refreshToken);
        Task<RefreshToken> GetByIdAsync(int currentUserId);
        Task AddAsync(RefreshToken refreshToken);
        void Update(RefreshToken refreshToken);
    }
}
