using JobPortal.API.Common;
using JobPortal.Application.DTOs.MasterCodes;
using JobPortal.Application.Interfaces.MasterCodes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    [EnableCors("_allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class MasterCodeController : ControllerBase
    {
        private readonly ILogger<MasterCodeController> _logger;
        private readonly IMasterCodeService _masterCodeService;

        public MasterCodeController(ILogger<MasterCodeController> logger, IMasterCodeService masterCodeService)
        {
            _logger = logger;
            _masterCodeService = masterCodeService;
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetMasterCodes([FromQuery] string codeType)
        {
            try
            {
                var result = await _masterCodeService.GetMasterCodesByTypeAsync(codeType);
                if (!result.IsSuccess)
                    return BadRequest(ApiResponse<List<MasterCodeDto>>.FailResponse(result.Message));

                return Ok(ApiResponse<List<MasterCodeDto>>.SuccessResponse(result.Data, result.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while fetching master codes by type : " + ex.Message);
                return BadRequest(ApiResponse<List<MasterCodeDto>>.FailResponse(ex.Message));
            }
            finally
            {
                _logger.LogInformation("Master codes by type request completed.");
            }
        }
    }
}
