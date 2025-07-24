using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces.Jobs;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Entities.Job;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace JobPortal.Application.Services
{
    public class JobService : IJobService
    {
        private readonly ILogger<JobService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;

        public JobService(ILogger<JobService> logger,IHttpContextAccessor httpContextAccessor, IMapper mapper, IUnitOfWork uow) 
        { 
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
            _uow = uow;
        }

        private int GetCurrentUserId()
        {
            //Find logged in user id 
            var userIdString = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdString, out var id) ? id : throw new UnauthorizedAccessException();
        }

        public async Task<Result<IEnumerable<JobListDto>>> GetAllJobsAsync()
        {
            var jobs = await _uow.Jobs.GetAllAsync();
            var result = _mapper.Map<IEnumerable<JobListDto>>(jobs);
            return Result<IEnumerable<JobListDto>>.Success(result, "Jobs retrieved successfully.");
        }

        public async Task<Result<IEnumerable<JobListDto>>> GetAllFilterJobOpeningAsync(JobFilterDto jobFilterRequest)
        {
            //Find all jobs with filters
            var jobs = await _uow.Jobs.GetAllWithFilterAsync(jobFilterRequest);
            if (jobs == null)
            {
                _logger.LogWarning("Job not found in GetAllFilterJobs");
                return Result<IEnumerable<JobListDto>>.Fail("Job not found.");
            }

            if (jobs != null && !jobs.Any())
            {
                _logger.LogWarning("Jobs not found with applied filters.");
                return Result<IEnumerable<JobListDto>>.Fail("Cannot found jobs with applied filters.");
            }

            var result = _mapper.Map<IEnumerable<JobListDto>>(jobs);
            return Result<IEnumerable<JobListDto>>.Success(result, "Jobs retrieved successfully.");
        }

        public async Task<Result<JobDto>> GetJobByIdAsync(int id) 
        {
            //Find job using id
            var job = await _uow.Jobs.GetByIdAsync(id);
            if (job == null || !job.IsActive) 
            {
                _logger.LogWarning("Job not found in GetByUsername with id : {id}", id);
                return Result<JobDto>.Fail("Job not found.");      
            }

            var result = _mapper.Map<JobDto>(job);
            return Result<JobDto>.Success(result, "Job retrieved successfully.");
        }

        public async Task<Result<int>> AddJobAsync(CreateJobDto createJobDto)
        {
            //Check job status code id in master table is valid or not
            var isValidCode = await _uow.MasterCodes.IsValidCodeIdAsync(createJobDto.StatusId, createJobDto.StatusCodeType);
            if (!isValidCode)
            {
                _logger.LogWarning("Invalid code id for job status : {id}", createJobDto.StatusId);
                return Result<int>.Fail("Invalid status code id");
            }

            //Get current user id and date for job creation
            var currentUserId = GetCurrentUserId();
            var date = DateTime.Now;

            //Add current job details and map to dto
            var job = _mapper.Map<Job>(createJobDto);
            job.CreatedBy = currentUserId;
            job.CreatedOn = date;
            job.ModifiedBy = currentUserId;
            job.ModifiedOn = date;

            //Map job with master code id for status in JobStatusMapping table
            job.JobStatusMappings = new List<JobStatusMapping>
            {
                new JobStatusMapping
                {
                    MasterCodeId = createJobDto.StatusId,
                    CreatedBy = GetCurrentUserId(),
                    CreatedOn = date,
                    ModifiedBy = GetCurrentUserId(),
                    ModifiedOn = date,
                }
            };

            await _uow.Jobs.AddAsync(job);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(job.Id, "Job added successfully");
        }

        public async Task<Result<int>> UpdateJobAsync(UpdateJobDto updateJobDto)
        {

            //Find user data using id
            var job = await _uow.Jobs.GetByIdAsync(updateJobDto.Id);
            if(job == null)
            {
                _logger.LogWarning("Job not found in GetById with id : {id}", updateJobDto.Id);
                return Result<int>.Fail("Job Not Found");
            }

            //Get current user id and date for job update
            var currentUserId = GetCurrentUserId();
            var date = DateTime.Now;


            //Add current job details and map to dto
            _mapper.Map(updateJobDto, job);
            job.ModifiedBy = currentUserId;
            job.ModifiedOn = date;
            //var newJobStatus = new SetJobStatusDto
            //{
            //    Id = updateJobDto.Id,
            //    StatusId = updateJobDto.StatusId,
            //};

            await _uow.Jobs.UpdateAsync(job);
            //await SetJobStatusAsync(newJobStatus);
            return Result<int>.Success(job.Id, "Job updated successfully");

        }

        public async Task<Result<int>> DeleteJobAsync(int id)
        {
            //Get job by job id and check if exists
            var job = await _uow.Jobs.GetByIdAsync(id);
            if (job == null)
            {
                _logger.LogWarning("Job not found for deleting job with id : {id}", id);
                return Result<int>.Fail("Job Not Found");
            }

            await _uow.Jobs.DeleteAsync(job);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(job.Id, "Job deleted successfully");
        }

        public async Task<Result<int>> SetJobStatusAsync(SetJobStatusDto setJobStatusDto)
        {
            //Get job status by job id and check if exists
            var job = await _uow.Jobs.GetByIdAsync(setJobStatusDto.Id);
            if (job == null)
            {
                _logger.LogWarning("Job not found for update job status with id : {id}", setJobStatusDto.Id);
                return Result<int>.Fail("Job Not Found");
            }

            var isValidCode = await _uow.MasterCodes.IsValidCodeIdAsync(setJobStatusDto.StatusId, setJobStatusDto.StatusCodeType);
            if (!isValidCode)
            {
                _logger.LogWarning("Invalid status code id : {id}", setJobStatusDto.Id);
                return Result<int>.Fail("Invalid status code id.");
            }

            //Get last job status id and check if it is changed; if changed then update new status 
            var lastJobStatus = job.JobStatusMappings.Where(s => s.JobId == job.Id)
            .OrderByDescending(s => s.ModifiedOn)
            .Select(s => s.MasterCodeId).FirstOrDefault();

            if (lastJobStatus != setJobStatusDto.StatusId)
            {
                //Get current user id and date for job status update
                var currentUserId = GetCurrentUserId();
                var date = DateTime.Now;

                var newJobStatus = new JobStatusMapping
                {
                    JobId = setJobStatusDto.Id,
                    MasterCodeId = setJobStatusDto.StatusId,
                    CreatedBy = job.CreatedBy,
                    CreatedOn = job.CreatedOn,
                    ModifiedBy = GetCurrentUserId(),
                    ModifiedOn = date
                };
                await _uow.Jobs.SetJobStatusMappingAsync(newJobStatus);
            }

            await _uow.SaveChangesAsync();
            return Result<int>.Success(job.Id, "Job status updated successfully");
        }
    }
}
