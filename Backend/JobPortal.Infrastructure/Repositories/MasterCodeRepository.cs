using JobPortal.Application.Interfaces.MasterCodes;
using JobPortal.Domain.Entities.MasterCodes;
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

        public async Task<MasterCode> GetByIdAsync(int Id)
        {
            return await _dbContext.MasterCodes.FirstOrDefaultAsync(mc => mc.Id == Id);
        }

        public async Task<List<MasterCode>> GetByCodeTypeAsync(string codeType)
        {
            return await _dbContext.MasterCodes.Where(mc => mc.CodeType == codeType && mc.IsActive == true).ToListAsync();
        }

        public async Task<bool> IsValidCodeIdAsync(int id, string codeType)
        {
            return await _dbContext.MasterCodes.AnyAsync(mc => mc.Id == id && mc.CodeType == codeType);
        }

        public async Task AddAsync(MasterCode masterCode)
        {
            await _dbContext.MasterCodes.AddAsync(masterCode);
        }

        public void Update(MasterCode masterCode)
        {
            _dbContext.MasterCodes.Update(masterCode);
        }

        public void Delete(MasterCode masterCode)
        {
            _dbContext.MasterCodes.Update(masterCode);
        }
    }
}
