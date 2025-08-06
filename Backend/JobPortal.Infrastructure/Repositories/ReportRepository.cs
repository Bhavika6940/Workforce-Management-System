using JobPortal.Application.DTOs.Reports;
using JobPortal.Application.Interfaces.Reports;
using JobPortal.Domain.Constants;
using JobPortal.Domain.Entities.Jobs;
using JobPortal.Domain.Entities.Users;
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

        public async Task<List<OpenJobPositionReportDto>> OpenPositionJobsAsync()
        {
           var query =  await 
                _dbContext.Jobs
                .Where(j => j.IsActive)
                .Where(j => j.JobStatusMappings.Any(m => m.MasterCodeId == JobStatusCodes.Open))
                .Select(static j => new OpenJobPositionReportDto
                {
                     JobCode = j.JobCode,
                    Title = j.Title,
                    Department = j.Department,
                    Location = j.Location,
                    ModifiedOn = j.ModifiedOn
                })
                .ToListAsync();
            return query;
        }
    }
}
