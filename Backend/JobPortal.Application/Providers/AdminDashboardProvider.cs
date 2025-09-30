using JobPortal.Application.DTOs.Dashboard;
using JobPortal.Application.Interfaces.Dashboard;
using JobPortal.Domain.Constants;

namespace JobPortal.Application.Providers
{
    public class AdminDashboardProvider : IDashboardProvider
    {
        public string Role => RoleConstant.Admin;
        private readonly IAdminDashboardRepository _adminDashboardRepository;

        public AdminDashboardProvider(IAdminDashboardRepository adminDashboardRepository) 
        { 
            _adminDashboardRepository = adminDashboardRepository;
        }


        public async Task<List<DashboardModuleDto>> GetModulesAsync(int userId)
        {
            var totalUsers = await _adminDashboardRepository.GetTotalUsersAsync();
            var openJobs = await _adminDashboardRepository.GetOpenJobsAsync();

            return new List<DashboardModuleDto> {
                   new DashboardModuleDto 
                   { 
                       Name = nameof(DashboardConstant.TotalUsers),
                       DisplayName = DashboardConstant.TotalUsers,
                       Data = new { TotalUsers = totalUsers } 
                   },
                   new DashboardModuleDto 
                   { 
                       Name = nameof(DashboardConstant.OpenJobs),
                       DisplayName = DashboardConstant.OpenJobs,
                       Data = new { OpenJobs = openJobs} 
                   }
            };
        }
    }
}
