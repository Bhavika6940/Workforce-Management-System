using JobPortal.API.Common;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces.Jobs;
using JobPortal.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// Handles job-related operations such as creating, updating, deleting and retrieving jobs.
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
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

        #region Job Endpoints

        /// <summary>
        /// Get a paginated, sortable and searchable list of jobs. 
        /// </summary>
        /// <param name="jobFilterDto">Pagination, sorting and search parameters.</param>
        /// <returns>A paginated list of jobs with metadata.</returns>
        [Authorize(Policy = Policies.HRPolicy)]
        [HttpGet("get")]
        public async Task<IActionResult> GetAllFilterJobOpening([FromQuery] JobFilterDto jobFilterDto)
        {
            try
            {
                _logger.LogInformation("Received request to get all jobs");

                var result = await _jobService.GetAllFilterJobOpeningAsync(jobFilterDto);
                if(!result.IsSuccess)
                    return NotFound(ApiResponse<PaginatedResponse<JobListDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<PaginatedResponse<JobListDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching all jobs with filter : " + ex.Message);
                return BadRequest(ApiResponse<PaginatedResponse<JobListDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all jobs with filter request completed.");
            }
        }

        /// <summary>
        /// Get all jobs.
        /// </summary>
        /// <returns>Job details if found; otherwise not found result.</returns>
        [HttpGet("get/all")]
        public async Task<IActionResult> GetAllJobs()
        {
            try
            {
                var result = await _jobService.GetAllJobsAsync();
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<List<JobCodesDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<List<JobCodesDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetch all jobs: " + ex.Message);
                return BadRequest(ApiResponse<List<JobCodesDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all jobs request completed.");
            }
        }

        /// <summary>
        /// Get the details of a specific job by ID.
        /// </summary>
        /// <param name="id">The unique ID of the job.</param>
        /// <returns>Job details if found; otherwise not found result.</returns>
        [Authorize(Policy = Policies.HRPolicy)]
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
                _logger.LogError("Exception occurred while get job by id : " + ex.Message);
                return BadRequest(ApiResponse<JobDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get job by id request completed.");
            }
        }

        /// <summary>
        /// Create a new job opening.
        /// </summary>
        /// <param name="createJobDto">The job data to create.</param>
        /// <returns>The created job with its assigned id</returns>
        [Authorize(Policy = Policies.AdminOrHRPolicy)]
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
                _logger.LogError("Exception occurred while adding new job : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Add job request completed.");
            }
        }

        /// <summary>
        /// Update an existing job opening.
        /// </summary>
        /// <param name="updateJobDto">The updated job data.</param>
        /// <returns>The updated job ID if exists; otherwise not found.</returns>
        [Authorize(Policy = Policies.HRPolicy)]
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
                _logger.LogError("Exception occurred while updating job : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Update job request completed.");
            }
        }

        /// <summary>
        /// Deletes a job by its ID.
        /// </summary>
        /// <param name="id">The ID of the job to delete.</param>
        /// <returns>The deleted job ID if exists; otherwise not found.</returns>
        [Authorize(Policy = Policies.HRPolicy)]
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
                _logger.LogError("Exception occurred while deleting job : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Delete job request completed.");
            }
        }

        /// <summary>
        /// Updates only job status by status id and type.
        /// </summary>
        /// <param name="setJobStatusDto">The status id and type data.</param>
        /// <returns>Updates job status if found; otherwise not found.</returns>
        [Authorize(Policy = Policies.HiringPolicy)]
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
                _logger.LogError("Exception occurred while set job status : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Set job status request completed.");
            }
        }

        #endregion
    }
}