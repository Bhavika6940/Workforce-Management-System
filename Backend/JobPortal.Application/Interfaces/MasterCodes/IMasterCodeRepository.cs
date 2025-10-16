using JobPortal.Application.DTOs.MasterCodes;
using JobPortal.Domain.Entities.MasterCodes;

namespace JobPortal.Application.Interfaces.MasterCodes
{
    public interface IMasterCodeRepository
    {
        Task<MasterCode> GetByIdAsync(int Id);
        Task<List<MasterCode>> GetByCodeTypeAsync(List<string> codeTypes);
        Task<List<string>> GetAllCodeTypesAsync();
        Task<bool> IsValidCodeIdAsync(int id, string codeType);
        Task<(List<MasterCode>, int count)> GetAllAsync(MasterCodeFiltersDto masterCodeFiltersDto);
        Task AddAsync(MasterCode masterCode);
        void Update(MasterCode masterCode);
        void Delete(MasterCode masterCode);
    }
}
