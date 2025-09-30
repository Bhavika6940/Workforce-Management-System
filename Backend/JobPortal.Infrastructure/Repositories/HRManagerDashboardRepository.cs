using JobPortal.Application.Common;
using JobPortal.Application.Interfaces.Dashboard;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class HRManagerDashboardRepository : IHRManagerDashboardRepository
    {
        private readonly AppDBContext _dbContext;

        public HRManagerDashboardRepository(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> GetPendingInterviewsAsync()
        {
            return await _dbContext.InterviewRounds
                .CountAsync(i => i.IsActive);
        }

        public async Task<int> GetTotalApplicantsAsync()
        {
            return await _dbContext.Applicants.CountAsync(j => j.IsActive);
        }
    }
}
