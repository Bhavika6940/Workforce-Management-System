using JobPortal.Domain.Entities.MasterCodes;

namespace JobPortal.Application.Interfaces.MasterCodes
{
    public interface IMasterCodeRepository
    {
        Task<MasterCode> GetByIdAsync(int Id);
        Task<List<MasterCode>> GetByCodeTypeAsync(string codeType);
        Task<bool> IsValidCodeIdAsync(int id, string codeType);
        Task AddAsync(MasterCode masterCode);
        void Update(MasterCode masterCode);
        void Delete(MasterCode masterCode);
    }
}
