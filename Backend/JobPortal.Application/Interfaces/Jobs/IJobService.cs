using JobPortal.Application.DTOs;
using JobPortal.Application.DTOs.Job;

namespace JobPortal.Application.Interfaces.Jobs
{
    public interface IJobService
    {
        Task<IEnumerable<JobListDto>> GetAllJobsAsync();
        Task<JobDto> GetJobByIdAsync(int id);
        Task AddJobAsync(CreateJobDto dto);
        Task UpdateJobAsync(UpdateJobDto dto);
        Task DeleteJobAsync(int id);
        Task SetJobStatusAsync(SetJobStatusDto dto);
    }
}
