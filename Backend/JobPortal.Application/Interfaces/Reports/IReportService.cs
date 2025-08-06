using JobPortal.Application.Common;
using JobPortal.Application.DTOs.File;

namespace JobPortal.Application.Interfaces.Reports
{
    public interface IReportService
    {
        Task<Result<FileResponseDto>> GenerateOpenJobPositionsExcelAsync();
    }
}
