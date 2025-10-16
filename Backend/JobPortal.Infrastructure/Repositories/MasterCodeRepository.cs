using JobPortal.Application.DTOs.MasterCodes;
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

        public async Task<List<MasterCode>> GetByCodeTypeAsync(List<string> codeTypes)
        {
            return await _dbContext.MasterCodes
                .Where(mc => codeTypes.Contains(mc.CodeType) 
                && !string.IsNullOrWhiteSpace(mc.CodeType) 
                && mc.IsActive == true)
                .ToListAsync();
        }

        public async Task<List<string>> GetAllCodeTypesAsync()
        {
            return await _dbContext.MasterCodes
                            .Where(mc => mc.IsActive)
                            .Select(mc => mc.CodeType)
                            .Distinct()
                            .ToListAsync();
        }

        public async Task<bool> IsValidCodeIdAsync(int id, string codeType)
        {
            return await _dbContext.MasterCodes.AnyAsync(mc => mc.Id == id && mc.CodeType == codeType);
        }

        public async Task<(List<MasterCode>, int count)> GetAllAsync(MasterCodeFiltersDto masterCodeFiltersDto)
        {
            var query = _dbContext.MasterCodes.AsQueryable();

            //Filtering Master Codes
            if (!string.IsNullOrWhiteSpace(masterCodeFiltersDto.SearchTerm))
            {
                var search = masterCodeFiltersDto.SearchTerm.ToLower();
                query = query.Where(mc =>
                 mc.CodeType.ToLower().Contains(search) ||
                 mc.CodeName.ToLower().Contains(search) ||
                 mc.DisplayName.ToLower().Contains(search)                
                );
            }

            //Sorting Master Codes
            bool isDesc = masterCodeFiltersDto.SortDirection?.ToLower() == "desc";
            query = masterCodeFiltersDto.SortBy?.ToLower() switch
            {
                "id" => isDesc ? query.OrderByDescending(mc => mc.Id) : query.OrderBy(mc => mc.Id),
                _ => isDesc ? query.OrderByDescending(mc => mc.CodeName) : query.OrderBy(mc => mc.CodeName),
            };

            //Total count before pagination
            int totalCount = await query.CountAsync();

            //Pagination
            var masterCodes = await query
                .Skip((masterCodeFiltersDto.PageNumber - 1) * masterCodeFiltersDto.PageSize)
                .Take(masterCodeFiltersDto.PageSize)
                .ToListAsync();

            return (masterCodes, totalCount);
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
