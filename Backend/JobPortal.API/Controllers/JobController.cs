using JobPortal.API.Common;
using JobPortal.Application.DTOs;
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
        private readonly ILogger<JobController> _logger;
        private readonly IJobService _jobService;

        public JobController(ILogger<JobController> logger,IJobService jobService)
        {
            _logger = logger;
            _jobService = jobService;
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetAllJobs()
        {
            try
            {
                _logger.LogInformation("Get all jobs called.");

                var result = await _jobService.GetAllJobsAsync();
                return Ok(ApiResponse<IEnumerable<JobListDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while fetching all jobs : " + ex.Message);
                return BadRequest(ApiResponse<JobListDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all jobs request completed.");
            }
        }

        [HttpGet("get/filter")]
        public async Task<IActionResult> GetAllFilterJobOpening([FromQuery] JobFilterDto jobFilterDto)
        {
            try
            {
                var result = await _jobService.GetAllFilterJobOpeningAsync(jobFilterDto);
                if(!result.IsSuccess)
                    return NotFound(ApiResponse<IEnumerable<JobListDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<IEnumerable<JobListDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while fetching all jobs with filter : " + ex.Message);
                return BadRequest(ApiResponse<JobListDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all jobs with filter request completed.");
            }
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetJobById(int id)
        {
            try
            {
                var result = await _jobService.GetJobByIdAsync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<JobDto>.FailResponse(result.Message));

                return Ok(ApiResponse<JobDto>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while get job by id : " + ex.Message);
                return BadRequest(ApiResponse<JobDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get job by id request completed.");
            }
        }

        [Authorize(Roles = "Admin,HRManager")]
        [HttpPost("add")]
        public async Task<IActionResult> AddJobs([FromBody] CreateJobDto createJobDto)
        {
            try
            {
                var result = await _jobService.AddJobAsync(createJobDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while adding new job : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Add job request completed.");
            }
        }

        [Authorize(Roles = "Admin,HRManager")]
        [HttpPut("update")]
        public async Task<IActionResult> UpdateJobs([FromBody] UpdateJobDto updateJobDto)
        {
            try
            {
                var result = await _jobService.UpdateJobAsync(updateJobDto);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while updating job : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Update job request completed.");
            }
        }

        [Authorize(Roles = "Admin,HRManager")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteJobs(int id)
        {
            try
            {
                var result = await _jobService.DeleteJobAsync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while deleting job : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Delete job request completed.");
            }
        }

        [Authorize(Roles = "Admin,HiringManager")]
        [HttpPatch("set-status")]
        public async Task<IActionResult> SetJobStatus([FromBody] SetJobStatusDto setJobStatusDto)
        {
            try
            {
                var result = await _jobService.SetJobStatusAsync(setJobStatusDto);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while set job status : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Set job status request completed.");
            }
        }
    }
}