using JobPortal.Application.Common;
using JobPortal.Application.DTOs.MasterCodes;

namespace JobPortal.Application.Interfaces.MasterCodes
{
    public interface IMasterCodeService
    {
        Task<Result<List<MasterCodeDto>>> GetMasterCodesByTypeAsync(string CodeType);
        Task<Result<bool>> CheckValidMasterCodeAsync(int id, string codeType);
    }
}
