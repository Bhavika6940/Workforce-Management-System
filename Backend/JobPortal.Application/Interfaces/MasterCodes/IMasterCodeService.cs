using JobPortal.Application.Common;
using JobPortal.Application.DTOs.MasterCodes;

namespace JobPortal.Application.Interfaces.MasterCodes
{
    public interface IMasterCodeService
    {
        Task<Result<PaginatedResponse<MasterCodeListDto>>> GetAllAsync(MasterCodeFiltersDto masterCodeFiltersDto);
        Task<Result<MasterCodeDto>> GetByMasterCodeIdAsync(int id);
        Task<Result<Dictionary<string, List<MasterCodeDto>>>> GetMasterCodesByTypeAsync(List<string> CodeTypes);
        Task<Result<List<string>>> GetAllMasterCodeTypes();
        Task<Result<bool>> CheckValidMasterCodeAsync(int id, string codeType);
        Task<Result<int>> AddMasterCodeAsync(CreateMasterCodeDto createMasterCodeDto);
        Task<Result<int>> UpdateMasterCodeAsync(UpdateMasterCodeDto updateMasterCodeDto);
        Task<Result<int>> DeleteMasterCodeAsync(int id);
    }
}