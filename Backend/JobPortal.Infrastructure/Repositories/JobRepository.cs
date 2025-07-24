using JobPortal.Application.DTOs.Job;
using JobPortal.Application.DTOs.User;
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

        public async Task<(List<Job>, int count)> GetAllWithFilterAsync(JobFilterDto jobFilterDto)
        {
            var query = _dbContext.Jobs.Include(j => j.JobStatusMappings).ThenInclude(urm => urm.MasterCode)
            .Where(j => j.IsActive == true).AsQueryable();

            //Filtering jobs
            if (!string.IsNullOrWhiteSpace(jobFilterDto.SearchTerm))
            {
                var search = jobFilterDto.SearchTerm.ToLower();
                query = query.Where(j =>
                 j.Title.ToLower().Contains(search) ||
                 j.Department.ToLower().Contains(search) ||
                 j.JobDescription.ToLower().Contains(search) ||
                 j.Location.ToLower().Contains(search)
                );
            }

            //Sorting jobs
            bool isDesc = jobFilterDto.SortDirection?.ToLower() == "desc";
            query = jobFilterDto.SortBy?.ToLower() switch
            {
                "email" => isDesc ? query.OrderByDescending(j => j.Title) : query.OrderBy(j => j.Title),
                _ => isDesc ? query.OrderByDescending(j => j.Department) : query.OrderBy(j => j.Department),
            };

            //Total count before pagination
            int totalCount = await query.CountAsync();

            //Pagination
            var jobs = await query
                .Skip((jobFilterDto.PageNumber - 1) * jobFilterDto.PageSize)
                .Take(jobFilterDto.PageSize)
                .ToListAsync();

            return (jobs, totalCount);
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
