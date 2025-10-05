using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces.Jobs;
using JobPortal.Domain.Constants;
using JobPortal.Domain.Entities.Jobs;
using JobPortal.Domain.Entities.MasterCodes;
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
            var query = _dbContext.Jobs
                .Include(j => j.JobStatusMappings.OrderByDescending(jsm => jsm.ModifiedOn))
                .ThenInclude(jsm => jsm.MasterCode)
                .AsQueryable();

            //Filtering jobs
            if (!string.IsNullOrWhiteSpace(jobFilterDto.SearchTerm))
            {
                var search = jobFilterDto.SearchTerm.ToLower();
                query = query.Where(j =>
                 j.Title.ToLower().Contains(search) ||
                 j.Department.ToLower().Contains(search) ||
                 j.JobCode.ToLower().Contains(search) ||
                 j.Location.ToLower().Contains(search)
                );
            }

            //Sorting jobs
            bool isDesc = jobFilterDto.SortDirection?.ToLower() == "desc";
            query = jobFilterDto.SortBy?.ToLower() switch
            {
                "id" => isDesc ? query.OrderByDescending(j => j.Id) : query.OrderBy(j => j.Id),
                _ => isDesc ? query.OrderByDescending(j => j.Title) : query.OrderBy(j => j.Title),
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
            var query = await _dbContext.Jobs
                .Include(j => j.JobStatusMappings.OrderByDescending(jsm => jsm.ModifiedOn))
                .ThenInclude(jsm => jsm.MasterCode)
                .FirstOrDefaultAsync(j => j.Id == id);
            return query;
        }

        public async Task<List<JobCodesDto>> GetAllAsync()
        {
            var query = await _dbContext.Jobs
                .Where(j => j.IsActive)
                .Select(j => new
                {
                    Job = j,
                    LatestStatus = j.JobStatusMappings
                        .OrderByDescending(jsm => jsm.ModifiedOn)
                        .FirstOrDefault()
                })
                .Where(x => x.LatestStatus != null && x.LatestStatus.MasterCodeId == JobStatusCodes.Open)
                .Select(j => new JobCodesDto 
                { 
                    Id = j.Job.Id, 
                    JobCode = j.Job.JobCode
                })
                .ToListAsync();
            return query;
        }


        public async Task<bool> isJobCodeAlreadyExists(string jobCode)
        {
            return await _dbContext.Jobs
            .AnyAsync(j => j.JobCode == jobCode);
        }

        public async Task AddAsync(Job job)
        {
            await _dbContext.Jobs.AddAsync(job);
        }

        public void Update(Job job)
        {
            _dbContext.Jobs.Update(job);
        }

        public void Delete(Job job)
        {
            _dbContext.Jobs.Update(job);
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
