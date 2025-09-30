using JobPortal.Application.Common;

namespace JobPortal.Application.Interfaces.Dashboard
{
    public interface IAdminDashboardRepository
    {
        Task<int> GetTotalUsersAsync();
        Task<int> GetOpenJobsAsync();
    }
}
