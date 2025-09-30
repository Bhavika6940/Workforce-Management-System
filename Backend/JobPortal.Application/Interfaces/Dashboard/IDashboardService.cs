using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Dashboard;

namespace JobPortal.Application.Interfaces.Dashboard
{
    public interface IDashboardService
    {
        Task<Result<DashboardDto>> GetDashboardAsync();
    }
}
