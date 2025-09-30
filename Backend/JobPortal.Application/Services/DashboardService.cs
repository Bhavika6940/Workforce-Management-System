using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Dashboard;
using JobPortal.Application.Interfaces.Dashboard;
using JobPortal.Application.Interfaces.Shared;
using Microsoft.Extensions.Logging;

namespace JobPortal.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private ILogger<DashboardService> _logger;
        private readonly IEnumerable<IDashboardProvider> _dashboardProvider;
        private readonly IUserContextService _userContextService;

        public DashboardService(ILogger<DashboardService> logger, IEnumerable<IDashboardProvider> dashboardProvider, IUserContextService userContextService)
        {
            _logger = logger;
            _dashboardProvider = dashboardProvider;
            _userContextService = userContextService;
        }

        public async Task<Result<DashboardDto>> GetDashboardAsync()
        {
            var userId = _userContextService.GetCurrentUserId();
            var role = _userContextService.GetUserRole();

            var dashboard = new DashboardDto();
            var provider = _dashboardProvider.FirstOrDefault(p =>
                string.Equals(p.Role, role, StringComparison.OrdinalIgnoreCase));

            if (provider != null) 
            {
                var modules = await provider.GetModulesAsync(userId);
                dashboard.Modules.AddRange(modules);
            }

            if(dashboard.Modules == null)
            {
                _logger.LogError("Exception occurred while fetching dashboard data : " + dashboard.Modules);
                return Result<DashboardDto>.Fail("Dashboard data fetching failed.");
            }

            return Result<DashboardDto>.Success(dashboard, "Dashboard data retrieved successfully.");
        }
    }
}
