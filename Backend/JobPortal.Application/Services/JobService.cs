using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces.Jobs;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Constants;
using JobPortal.Domain.Entities.Jobs;
using Microsoft.Extensions.Logging;

namespace JobPortal.Application.Services
{
    public class JobService : IJobService
    {
        private readonly ILogger<JobService> _logger;
        private readonly IUserContextService _userContext;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;

        public JobService(ILogger<JobService> logger, IUserContextService userContext, IMapper mapper, IUnitOfWork uow) 
        { 
            _logger = logger;
            _userContext = userContext;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<Result<PaginatedResponse<JobListDto>>> GetAllFilterJobOpeningAsync(JobFilterDto jobFilterRequest)
        {
            //Find all jobs with filters
            var (jobs, totalCount) = await _uow.Jobs.GetAllWithFilterAsync(jobFilterRequest);
            var jobsDto = _mapper.Map<List<JobListDto>>(jobs);

            var result = new PaginatedResponse<JobListDto>(jobsDto, totalCount,
                jobFilterRequest.PageNumber, jobFilterRequest.PageSize);
            if (result == null)
            {
                _logger.LogWarning("Job not found.");
                return Result<PaginatedResponse<JobListDto>>.Fail("Job not found");
            }

            return Result<PaginatedResponse<JobListDto>>.Success(result, "Jobs retrieved successfully.");
        }
        
         public async Task<Result<List<JobCodesDto>>> GetAllJobsAsync()
         {
            //Find all jobs
            var jobs = await _uow.Jobs.GetAllAsync();
            if (jobs == null || jobs.Count <= 0)
            {
                _logger.LogWarning("Jobs not found.");
                return Result<List<JobCodesDto>>.Fail("Jobs not found.");
            }

            return Result<List<JobCodesDto>>.Success(jobs, "Job retrieved successfully.");
         }

        public async Task<Result<JobDto>> GetJobByIdAsync(int id) 
        {
            //Find job using id
            var job = await _uow.Jobs.GetByIdAsync(id);
            if (job == null) 
            {
                _logger.LogWarning("Job not found in GetByUsername with id : {id}", id);
                return Result<JobDto>.Fail("Job not found.");      
            }

            var result = _mapper.Map<JobDto>(job);
            return Result<JobDto>.Success(result, "Job retrieved successfully.");
        }

        public async Task<Result<int>> AddJobAsync(CreateJobDto createJobDto)
        {
            bool isJobCodeAlreadyExists = await _uow.Jobs.isJobCodeAlreadyExists(createJobDto.JobCode);
            if (isJobCodeAlreadyExists)
            {
                _logger.LogWarning("Job code already exists : {id}", createJobDto.JobCode);
                return Result<int>.Fail("Same Job Code already exist. Try using different Job Code.");
            }

            //Get current user id and date for job creation
            var currentUserId = _userContext.GetCurrentUserId();

            //Add current job details and map to dto
            var job = _mapper.Map<Job>(createJobDto);
            job.CreatedBy = currentUserId;
            job.ModifiedBy = currentUserId;

            //Map job with master code id for status in JobStatusMapping table
            job.JobStatusMappings = new List<JobStatusMapping>
            {
                new JobStatusMapping
                {
                    MasterCodeId = JobStatusCodes.Open,
                    CreatedBy = currentUserId,
                    ModifiedBy = currentUserId,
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
            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;

            //Add current job details and map to dto
            _mapper.Map(updateJobDto, job);
            job.ModifiedBy = currentUserId;
            job.ModifiedOn = date;

            _uow.Jobs.Update(job);
            await _uow.SaveChangesAsync();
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

            //check if job is linked to any applicant
            bool IsJobLinkedToApplicant = await _uow.Applicants.IsJobLinkedToApplicant(id);
            if (IsJobLinkedToApplicant)
            {
                _logger.LogWarning("Cannot delete this job {id} as it is already linked to the applicant.", id);
                return Result<int>.Fail("Cannot delete this job as it is already linked to the applicant.");
            }

            //Soft delete job and job mappings
            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;
            job.ModifiedBy = currentUserId;
            job.ModifiedOn = date;
            job.IsDeleted = true;

            foreach(var mapping in job.JobStatusMappings)
            {
                mapping.IsDeleted = true;
                mapping.ModifiedBy = currentUserId;
                mapping.ModifiedOn = date;
            }

            _uow.Jobs.Delete(job);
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
                var currentUserId = _userContext.GetCurrentUserId();

                var newJobStatus = new JobStatusMapping
                {
                    JobId = setJobStatusDto.Id,
                    MasterCodeId = setJobStatusDto.StatusId,
                    CreatedBy = job.CreatedBy,
                    CreatedOn = job.CreatedOn,
                    ModifiedBy = currentUserId,
                    ModifiedOn = DateTime.Now
                };
                await _uow.Jobs.SetJobStatusMappingAsync(newJobStatus);
            }

            await _uow.SaveChangesAsync();
            return Result<int>.Success(job.Id, "Job status updated successfully");
        }
    }
}
