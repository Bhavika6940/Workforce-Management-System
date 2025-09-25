using JobPortal.Application.DTOs.Job;
using JobPortal.Domain.Entities.Jobs;

namespace JobPortal.Application.Interfaces.Jobs
{
    public interface IJobRepository
    {
        Task<(List<Job>, int count)> GetAllWithFilterAsync(JobFilterDto jobFilterDto);
        Task<List<JobCodesDto>> GetAllAsync();
        Task<Job> GetByIdAsync(int id);
        Task<bool> isJobCodeAlreadyExists(string jobCode);
        Task AddAsync(Job job);
        void Update(Job job);
        void Delete(Job job);
        Task<bool> HasJobsCreatedByUserAsync(int userId);
        Task SetJobStatusMappingAsync(JobStatusMapping jobStatusMapping);
    }
}
