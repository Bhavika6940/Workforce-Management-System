using JobPortal.Application.Common;
using JobPortal.Application.Interfaces.Dashboard;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class AdminDashboardRepository : IAdminDashboardRepository
    {
        private readonly AppDBContext _dbContext;

        public AdminDashboardRepository(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> GetOpenJobsAsync()
        {
            return await _dbContext.Jobs.CountAsync(j => j.IsActive);
        }

        public async Task<int> GetTotalUsersAsync()
        {
            return await _dbContext.Users.CountAsync(u => u.IsActive);
        }
    }
}
