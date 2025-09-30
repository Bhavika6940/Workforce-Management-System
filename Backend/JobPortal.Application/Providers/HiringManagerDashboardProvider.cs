using JobPortal.Application.DTOs.Dashboard;
using JobPortal.Application.Interfaces.Dashboard;
using JobPortal.Domain.Constants;

namespace JobPortal.Application.Providers
{
    public class HiringManagerDashboardProvider : IDashboardProvider
    {
        public string Role => RoleConstant.HiringManager;
        private readonly IHiringManagerDashboardRepository _hiringManagerDashboardRepository;

        public HiringManagerDashboardProvider(IHiringManagerDashboardRepository hiringManagerDashboardRepository)
        {
            _hiringManagerDashboardRepository = hiringManagerDashboardRepository;
        }

        public async Task<List<DashboardModuleDto>> GetModulesAsync(int userId)
        {
            var applicantEvaluations = await _hiringManagerDashboardRepository.GetAssignedApplicantEvaluationsAsync(userId);

            return new List<DashboardModuleDto>
            {
                new DashboardModuleDto 
                { 
                    Name = nameof(DashboardConstant.ApplicantEvaluations),
                    DisplayName = DashboardConstant.ApplicantEvaluations,
                    Data = new { ApplicantEvaluations = applicantEvaluations } 
                },
            };
        }
    }
}
