using JobPortal.API.Common;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.MasterCodes;
using JobPortal.Application.Interfaces.MasterCodes;
using JobPortal.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    /// <summary>
    /// Handles mastercode-related operations such as creating, updating, deleting and retrieving master codes.
    /// </summary>
    [EnableCors("allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MasterCodeController : ControllerBase
    {
        private readonly ILogger<MasterCodeController> _logger;
        private readonly IMasterCodeService _masterCodeService;

        public MasterCodeController(ILogger<MasterCodeController> logger, IMasterCodeService masterCodeService)
        {
            _logger = logger;
            _masterCodeService = masterCodeService;
        }

        #region MasterCode Endpoints

        /// <summary>
        /// Get a paginated, sortable and searchable list of master codes. 
        /// </summary>
        /// <param name="masterCodeFiltersDto">Pagination, sorting and search parameters.</param>
        /// <returns>A paginated list of master codes with metadata.</returns>
        [HttpGet("get")]
        [HasPermission(Permission.MasterCode_ViewAll)]
        public async Task<IActionResult> GetAllMasterCodes([FromQuery] MasterCodeFiltersDto masterCodeFiltersDto)
        {
            try
            {
                _logger.LogInformation("Received request to get all master codes");

                var result = await _masterCodeService.GetAllAsync(masterCodeFiltersDto);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<PaginatedResponse<MasterCodeListDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<PaginatedResponse<MasterCodeListDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching all master codes : " + ex.Message);
                return BadRequest(ApiResponse<PaginatedResponse<MasterCodeListDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get all master codes request completed.");
            }
        }

        /// <summary>
        /// Get a master code by their unique ID.
        /// </summary>
        /// <param name="id">Master Code ID.</param>
        /// <returns>Master code details if found; otherwise not found result.</returns>
        [HttpGet("get/{id}")]
        [HasPermission(Permission.MasterCode_View)]
        public async Task<IActionResult> GetByMasterCodeId(int id)
        {
            try
            {
                var result = await _masterCodeService.GetByMasterCodeIdAsync(id);
                if (!result.IsSuccess)
                    return NotFound(ApiResponse<MasterCodeDto>.FailResponse(result.Message));

                return Ok(ApiResponse<MasterCodeDto>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching master code by id : " + ex.Message);
                return BadRequest(ApiResponse<MasterCodeDto>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Get master code by id request completed for master code {id}", id);
            }
        }

        /// <summary>
        /// Get master code from type
        /// </summary>
        /// <param name="codeTypes">CodeTypes of master code</param>
        /// <returns>List of master codes with same code types</returns>
        [HttpPost("types/get")]
        public async Task<IActionResult> GetMasterCodes([FromBody] List<string> codeTypes)
        {
            try
            {
                var result = await _masterCodeService.GetMasterCodesByTypeAsync(codeTypes);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<Dictionary<string, List<MasterCodeDto>>>.FailResponse(result.Message));

                return Ok(ApiResponse<Dictionary<string, List<MasterCodeDto>>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching master codes by type : " + ex.Message);
                return BadRequest(ApiResponse<Dictionary<string, List<MasterCodeDto>>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Master codes by type request completed.");
            }
        }

        /// <summary>
        ///// Get all master code types 
        ///// </summary>
        ///// <returns>List of master codes with all code types</returns>
        [HttpGet("types/get/all")]
        public async Task<IActionResult> GetAllMasterCodeTypes()
        {
            try
            {
                var result = await _masterCodeService.GetAllMasterCodeTypes();
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<List<string>>.FailResponse(result.Message));

                return Ok(ApiResponse<List<string>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching master code types : " + ex.Message);
                return BadRequest(ApiResponse<List<string>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Master codes types request completed.");
            }
        }

        /// <summary>
        /// Add new master code
        /// </summary>
        /// <param name="createMasterCodeDto">Master code id, code type, code name and display name.</param>
        /// <returns>Id of the newly added master code.</returns>
        [HttpPost("add")]
        [HasPermission(Permission.MasterCode_Create)]
        public async Task<IActionResult> AddMasterCode([FromBody] CreateMasterCodeDto createMasterCodeDto)
        {
            try
            {
                var result = await _masterCodeService.AddMasterCodeAsync(createMasterCodeDto);

                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching adding master code : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Master code add request completed.");
            }
        }

        /// <summary>
        /// Update existing master code
        /// </summary>
        /// <param name="updateMasterCodeDto">Master code id, display name and sort order.</param>
        /// <returns>Updated master code id.</returns>
        [HttpPut("update")]
        [HasPermission(Permission.MasterCode_Update)]
        public async Task<IActionResult> UpdateMasterCode([FromBody] UpdateMasterCodeDto updateMasterCodeDto)
        {
            try
            {
                var result = await _masterCodeService.UpdateMasterCodeAsync(updateMasterCodeDto);

                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching updating master code : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Master code update request completed.");
            }
        }

        /// <summary>
        /// Delete master code by using id
        /// </summary>
        /// <param name="id">Master code id.</param>
        /// <returns>Deleted master code id.</returns>
        [HttpDelete("delete/{id}")]
        [HasPermission(Permission.MasterCode_Delete)]
        public async Task<IActionResult> DeleteMasterCode(int id)
        {
            try
            {
                var result = await _masterCodeService.DeleteMasterCodeAsync(id);

                if (!result.IsSuccess)
                    return NotFound(ApiResponse<int>.FailResponse(result.Message));

                return Ok(ApiResponse<int>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occurred while fetching deleting master code : " + ex.Message);
                return BadRequest(ApiResponse<int>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Master code delete request completed.");
            }
        }

        #endregion
    }
}