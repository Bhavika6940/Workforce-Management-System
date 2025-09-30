using JobPortal.Application.Common;

namespace JobPortal.Application.Interfaces.Dashboard
{
    public interface IInterviewerDashboardRepository
    {
        Task<int> GetUpcomingInterviewsAsync(int userId);
    }
}