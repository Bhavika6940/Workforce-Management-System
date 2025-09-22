using JobPortal.Application.Common;
using JobPortal.Application.DTOs;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.DTOs.User;

namespace JobPortal.Application.Interfaces.Jobs
{
    public interface IJobService
    {
        Task<Result<PaginatedResponse<JobListDto>>> GetAllFilterJobOpeningAsync(JobFilterDto jobFilterDto);
        Task<Result<JobDto>> GetJobByIdAsync(int id);
        Task<Result<List<JobCodesDto>>> GetAllJobsAsync();
        Task<Result<int>> AddJobAsync(CreateJobDto dto);
        Task<Result<int>> UpdateJobAsync(UpdateJobDto dto);
        Task<Result<int>> DeleteJobAsync(int id);
        Task<Result<int>> SetJobStatusAsync(SetJobStatusDto dto);
    }
}
