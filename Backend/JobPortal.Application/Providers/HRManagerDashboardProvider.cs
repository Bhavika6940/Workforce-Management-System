using JobPortal.Application.DTOs.Dashboard;
using JobPortal.Application.Interfaces.Dashboard;
using JobPortal.Domain.Constants;

namespace JobPortal.Application.Providers
{
    public class HRManagerDashboardProvider : IDashboardProvider
    {
        public string Role => RoleConstant.HRManager;
        private readonly IHRManagerDashboardRepository _hrManagerDashboardRepository;

        public HRManagerDashboardProvider (IHRManagerDashboardRepository hrManagerDashboardRepository) {
            _hrManagerDashboardRepository = hrManagerDashboardRepository;
        }

        public async Task<List<DashboardModuleDto>> GetModulesAsync(int userId)
        {
           var applicants  =  await _hrManagerDashboardRepository.GetTotalApplicantsAsync();
           var pendingInterviews = await _hrManagerDashboardRepository.GetPendingInterviewsAsync();

            return new List<DashboardModuleDto>
            {
                new DashboardModuleDto 
                { 
                    Name = nameof(DashboardConstant.TotalApplicants),
                    DisplayName = DashboardConstant.TotalApplicants,
                    Data = new { TotalApplicants = applicants } 
                },
                new DashboardModuleDto 
                { 
                    Name = nameof(DashboardConstant.PendingInterviews),
                    DisplayName = DashboardConstant.PendingInterviews,
                    Data = new { PendingInterviews = pendingInterviews } 
                }
            };
        }
    }
}
