using AutoMapper;
using JobPortal.Application.DTOs;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces.Jobs;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Entities.Job;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace JobPortal.Application.Services
{
    public class JobService : IJobService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;

        public JobService(IHttpContextAccessor httpContextAccessor, IMapper mapper, IUnitOfWork uow) 
        { 
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
            _uow = uow;
        }

        private int GetCurrentUserId()
        {
            var userIdString = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdString, out var id) ? id : throw new UnauthorizedAccessException();
        }

        public async Task<IEnumerable<JobListDto>> GetAllJobsAsync()
        {
            var jobs = await _uow.Jobs.GetAllAsync();
            return _mapper.Map<IEnumerable<JobListDto>>(jobs);
        }

        public async Task<JobDto> GetJobByIdAsync(int id) 
        {
            var job = await _uow.Jobs.GetByIdAsync(id);
            if (job == null || !job.IsActive) 
            {
                throw new Exception("Job not found.");
            }
            return _mapper.Map<JobDto>(job);
        }

        public async Task AddJobAsync(CreateJobDto createJobDto)
        {
            var currentUserId = GetCurrentUserId();
            var date = DateTime.Now;
            var isValidCode = await _uow.MasterCodes.IsValidCodeIdAsync(createJobDto.StatusId, createJobDto.StatusCodeType);
            if (!isValidCode) 
                throw new InvalidOperationException("Invalid status code id.");

            var job = _mapper.Map<Job>(createJobDto);
            job.CreatedBy = currentUserId;
            job.CreatedOn = date;
            job.ModifiedBy = currentUserId;
            job.ModifiedOn = date;
            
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
        }

        public async Task UpdateJobAsync(UpdateJobDto updateJobDto)
        {
            var currentUserId = GetCurrentUserId();
            var date = DateTime.Now;

            var job = await _uow.Jobs.GetByIdAsync(updateJobDto.Id);
            if(job == null)
                throw new Exception("Job Not Found");

            var isValidCode = await _uow.MasterCodes.IsValidCodeIdAsync(updateJobDto.StatusId, updateJobDto.StatusCodeType);
            if (!isValidCode)
                throw new InvalidOperationException("Invalid status code id.");

            _mapper.Map(updateJobDto, job);
            job.ModifiedBy = currentUserId;
            job.ModifiedOn = date;
            var newJobStatus = new SetJobStatusDto
            {
                Id = updateJobDto.Id,
                StatusId = updateJobDto.StatusId,
            };

            await _uow.Jobs.UpdateAsync(job);
            await SetJobStatusAsync(newJobStatus);
        }

        public async Task DeleteJobAsync(int id)
        {
            var job = await _uow.Jobs.GetByIdAsync(id);
            if (job == null) 
                throw new Exception("Job Not Found.");

            await _uow.Jobs.DeleteAsync(job);
            await _uow.SaveChangesAsync();
        }

        public async Task SetJobStatusAsync(SetJobStatusDto setJobStatusDto)
        {
            var job = await _uow.Jobs.GetByIdAsync(setJobStatusDto.Id);
            if (job == null)
                throw new Exception("Job Not Found.");

            var lastJobStatus = job.JobStatusMappings.Where(s => s.JobId == job.Id)
            .OrderByDescending(s => s.ModifiedOn)
            .Select(s => s.MasterCodeId).FirstOrDefault();

            if (lastJobStatus != setJobStatusDto.StatusId)
            {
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
                await _uow.SaveChangesAsync();
            }
            else
            {
                await _uow.SaveChangesAsync();
            }
        }
    }
}
