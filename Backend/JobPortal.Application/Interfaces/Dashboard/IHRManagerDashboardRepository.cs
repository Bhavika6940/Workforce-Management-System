using JobPortal.Application.Common;

namespace JobPortal.Application.Interfaces.Dashboard
{
    public interface IHRManagerDashboardRepository
    {
        Task<int> GetTotalApplicantsAsync();
        Task<int> GetPendingInterviewsAsync();
    }
}
