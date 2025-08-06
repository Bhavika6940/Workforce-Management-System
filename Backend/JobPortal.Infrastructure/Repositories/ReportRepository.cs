using JobPortal.Application.Interfaces.Reports;
using JobPortal.Domain.Constants;
using JobPortal.Domain.Entities.Jobs;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Application.Services
{
    public class ReportRepository : IReportRepository
    {
        private readonly AppDBContext _dbContext;

        public ReportRepository(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task OpenPositionJobsAsync()
        {
            await _dbContext.Jobs
                .Where(j => j.IsActive)
                .Where(j => j.JobStatusMappings.Any(m => m.MasterCodeId == JobStatusCodes.Open))
                .Select(j => new
                {
                    j.Id,
                    j.Title,
                    j.Department,
                    j.Location,
                    j.ModifiedBy,
                    j.ModifiedOn
                })
                .ToListAsync();
        }
    }
}
