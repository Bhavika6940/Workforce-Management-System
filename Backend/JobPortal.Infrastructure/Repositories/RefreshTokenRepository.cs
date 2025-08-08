using JobPortal.Application.Interfaces.Auth;
using JobPortal.Domain.Entities.RefreshToken;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDBContext _dbContext;
        
        public RefreshTokenRepository(AppDBContext dbContext) 
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(RefreshToken refreshToken)
        {
            await _dbContext.RefreshTokens.AddAsync(refreshToken);
        }

        public void Update(RefreshToken refreshToken)
        {
            _dbContext.RefreshTokens.Update(refreshToken);
        }

        public async Task<RefreshToken> GetByRefreshTokenAsync(string refreshToken)
        {
            return await _dbContext.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == refreshToken);
        }

        public async Task<RefreshToken> GetByIdAsync(int currentUserId)
        {
            var query = await _dbContext.RefreshTokens
                .OrderByDescending(rt => rt.CreatedAt)
                .FirstOrDefaultAsync(rt => rt.UserId == currentUserId);
            return query;
        }
    }
}