using JobPortal.Application.DTOs.Reports;

namespace JobPortal.Application.Interfaces.Reports
{
    public interface IReportRepository
    {
        Task<List<OpenJobPositionReportDto>> OpenPositionJobsAsync();
    }
}
