using JobPortal.Application.Interfaces.Shared;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class MasterCodeRepository : IMasterCodeRepository
    {
        private readonly AppDBContext _dbContext;
        public MasterCodeRepository(AppDBContext dBContext) 
        {
            _dbContext = dBContext;
        }

        public async Task<bool> IsValidCodeIdAsync(int id, string codeType)
        {
            return await _dbContext.MasterCodes.AnyAsync(mc => mc.Id == id && mc.CodeType == codeType);
        }
    }
}
