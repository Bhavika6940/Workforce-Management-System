using JobPortal.Application.Interfaces.Reports;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    [EnableCors("_allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private ILogger<ReportController> _logger;
        private IReportService _reportService;

        public ReportController(ILogger<ReportController> logger, IReportService reportService)
        {
            _logger = logger;
            _reportService = reportService;
        }

        [HttpGet("open-positions")]
        public async Task<IActionResult> GetOpenPositionsReport()
        { 
            throw new NotImplementedException();
        }

        [HttpGet("hired-candidates")]
        public async Task<IActionResult> GetHiredCandidatesReport()
        {
            throw new NotImplementedException();
        }

        [HttpGet("pending-interviews")]
        public async Task<IActionResult> GetPendingInterviewsReport()
        {
            throw new NotImplementedException();
        }
    }
}
