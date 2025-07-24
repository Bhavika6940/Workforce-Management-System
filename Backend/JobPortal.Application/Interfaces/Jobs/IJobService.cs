using JobPortal.Application.Common;
using JobPortal.Application.DTOs;
using JobPortal.Application.DTOs.Job;

namespace JobPortal.Application.Interfaces.Jobs
{
    public interface IJobService
    {
        Task<Result<IEnumerable<JobListDto>>> GetAllJobsAsync();
        Task<Result<IEnumerable<JobListDto>>> GetAllFilterJobOpeningAsync(JobFilterDto jobFilterDto);
        Task<Result<JobDto>> GetJobByIdAsync(int id);
        Task<Result<int>> AddJobAsync(CreateJobDto dto);
        Task<Result<int>> UpdateJobAsync(UpdateJobDto dto);
        Task<Result<int>> DeleteJobAsync(int id);
        Task<Result<int>> SetJobStatusAsync(SetJobStatusDto dto);
    }
}
