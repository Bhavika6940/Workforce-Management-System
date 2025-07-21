using JobPortal.Application.DTOs;
using JobPortal.Application.DTOs.Common;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces.Jobs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobController : ControllerBase
    {
        private readonly IJobService _jobService;

        public JobController(IJobService jobService)
        {
            _jobService = jobService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllJobs()
        {
            try
            {
                var jobs = await _jobService.GetAllJobsAsync();
                return Ok(ApiResponse<IEnumerable<JobListDto>>.SuccessResponse(jobs, "Jobs retrieved successfully..!!!"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetJobById(int id)
        {
            try
            {
                var job = await _jobService.GetJobByIdAsync(id);
                return Ok(ApiResponse<JobDto>.SuccessResponse(job, "Job retrieved successfully..!!!"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [Authorize(Roles = "Admin,HRManager")]
        [HttpPost]
        public async Task<IActionResult> AddJobs([FromBody] CreateJobDto createJobDto)
        {
            try
            {
                await _jobService.AddJobAsync(createJobDto);
                return Ok(ApiResponse<string>.SuccessResponse(null, "Job added successfully.."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [Authorize(Roles = "Admin,HRManager")]
        [HttpPut]
        public async Task<IActionResult> UpdateJobs([FromBody] UpdateJobDto updateJobDto)
        {
            try
            {
                await _jobService.UpdateJobAsync(updateJobDto);
                return Ok(ApiResponse<string>.SuccessResponse(null, "Job updated successfully.."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [Authorize(Roles = "Admin,HRManager")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJobs(int id)
        {
            try
            {
                await _jobService.DeleteJobAsync(id);
                return Ok(ApiResponse<string>.SuccessResponse(null, "Job deleted successfully.."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }

        [HttpPatch("{set-status}")]
        public async Task<IActionResult> SetJobStatus([FromBody] SetJobStatusDto setJobStatusDto)
        {
            try
            {
                await _jobService.SetJobStatusAsync(setJobStatusDto);
                return Ok(ApiResponse<string>.SuccessResponse(null, "Job status changed successfully.."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
        }
    }
}