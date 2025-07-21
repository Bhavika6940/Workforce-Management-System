using JobPortal.Application.Interfaces.Jobs;
using JobPortal.Domain.Entities.Job;
using JobPortal.Domain.Entities.Shared;
using JobPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Infrastructure.Repositories
{
    public class JobRepository : IJobRepository
    {
        private readonly AppDBContext _dbContext;
        public JobRepository(AppDBContext dBContext) 
        { 
            _dbContext = dBContext;
        }

        public async Task<IEnumerable<Job>> GetAllAsync()
        {
            return await _dbContext.Jobs.Include(j => j.JobStatusMappings).ThenInclude(sm => sm.MasterCode)
                .Where(j => j.IsActive == true).ToListAsync();
        }

        public async Task<Job> GetByIdAsync(int id)
        {
            return await _dbContext.Jobs.Include(j => j.JobStatusMappings).FirstOrDefaultAsync(j => j.Id == id);
        }

        public async Task AddAsync(Job job)
        {
            await _dbContext.Jobs.AddAsync(job);
        }

        public async Task UpdateAsync(Job job)
        {
            _dbContext.Jobs.Update(job);
        }

        public async Task DeleteAsync(Job job)
        {
            _dbContext.Jobs.Remove(job);
        }

        public async Task<bool> HasJobsCreatedByUserAsync(int userId)
        {
            return await _dbContext.Jobs.AnyAsync(j => j.CreatedBy == userId);
        }

        public async Task SetJobStatusMappingAsync(JobStatusMapping jobStatusMapping)
        {
            await _dbContext.JobStatusMapping.AddAsync(jobStatusMapping);
        }

        public async Task<IEnumerable<MasterCode>> GetJobStatusMasterCodes()
        {
            return await _dbContext.MasterCodes.Where(m => m.CodeType == "JobStatus").ToListAsync();
        }
    }
}
