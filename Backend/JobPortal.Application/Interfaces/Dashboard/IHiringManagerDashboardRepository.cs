using JobPortal.Application.Common;

namespace JobPortal.Application.Interfaces.Dashboard
{
    public interface IHiringManagerDashboardRepository
    {
        Task<int> GetAssignedApplicantEvaluationsAsync(int userId);
    }
}
