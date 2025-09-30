using JobPortal.Application.DTOs.Dashboard;

namespace JobPortal.Application.Interfaces.Dashboard
{
    public interface IDashboardProvider
    {
        string Role { get; }
        Task<List<DashboardModuleDto>> GetModulesAsync(int userId);
    }
}
