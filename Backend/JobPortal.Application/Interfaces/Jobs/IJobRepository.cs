using JobPortal.Application.DTOs.Job;
using JobPortal.Domain.Entities.Job;

namespace JobPortal.Application.Interfaces.Jobs
{
    public interface IJobRepository
    {
        Task<IEnumerable<Job>> GetAllAsync();
        Task<IEnumerable<Job>> GetAllWithFilterAsync(JobFilterDto jobFilterDto);
        Task<Job> GetByIdAsync(int id);
        Task AddAsync(Job job);
        Task UpdateAsync(Job job);
        Task DeleteAsync(Job job);
        Task<bool> HasJobsCreatedByUserAsync(int userId);
        Task SetJobStatusMappingAsync(JobStatusMapping jobStatusMapping);
    }
}
