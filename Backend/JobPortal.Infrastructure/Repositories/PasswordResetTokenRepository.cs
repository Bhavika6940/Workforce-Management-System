using DocumentFormat.OpenXml.InkML;
using JobPortal.Application.Interfaces.Auth;
using JobPortal.Domain.Entities.Tokens;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class PasswordResetTokenRepository : IPasswordResetTokenRepository
    {
        private readonly AppDBContext _dbContext;

        public PasswordResetTokenRepository(AppDBContext dbContext) 
        {
            _dbContext = dbContext;
        }

        public async Task CreateAsync(PasswordResetToken token)
        {
            await _dbContext.PasswordResetToken.AddAsync(token);
        }

        public async Task<PasswordResetToken> GetValidTokenAsync(string token)
        {
            return await _dbContext.PasswordResetToken
               .FirstOrDefaultAsync(t => t.Token == token && !t.IsUsed && t.Expiry > DateTime.Now);
        }

        public void MarkAsUsedAsync(PasswordResetToken token)
        {
            _dbContext.PasswordResetToken.Update(token);
        }
    }
}
