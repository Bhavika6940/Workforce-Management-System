using JobPortal.Application.Common;
using JobPortal.Application.Interfaces.Dashboard;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class HiringMangerDashboardRepository : IHiringManagerDashboardRepository
    {
        private readonly AppDBContext _dbContext;

        public HiringMangerDashboardRepository(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> GetAssignedApplicantEvaluationsAsync(int userId)
        {
            return await _dbContext.ApplicantEvaluations.CountAsync(ae => ae.HiringManagerId == userId);
        }
    }
}
