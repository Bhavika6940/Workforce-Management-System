using JobPortal.Application.Common;
using JobPortal.Application.Interfaces.Dashboard;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class InterviewerDashboardRepository : IInterviewerDashboardRepository
    {
        private readonly AppDBContext _dbContext;

        public InterviewerDashboardRepository(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> GetUpcomingInterviewsAsync(int userId)
        {
            return await _dbContext.InterviewRounds.CountAsync(ir => ir.InterviewerId == userId);
        }
    }
}
