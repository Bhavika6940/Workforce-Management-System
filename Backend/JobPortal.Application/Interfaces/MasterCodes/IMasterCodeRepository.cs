using JobPortal.Domain.Entities.MasterCodes;

namespace JobPortal.Application.Interfaces.MasterCodes
{
    public interface IMasterCodeRepository
    {
        Task<List<MasterCode>> GetByCodeTypeAsync(string codeType);
        Task<bool> IsValidCodeIdAsync(int id, string codeType);
    }
}
