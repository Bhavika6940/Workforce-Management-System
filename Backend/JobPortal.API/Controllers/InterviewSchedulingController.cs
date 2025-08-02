using JobPortal.Application.Interfaces.Interview;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers
{
    [EnableCors("_allowSpecificOrigins")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin, HRManager")]
    public class InterviewSchedulingController : ControllerBase
    {
        private readonly ILogger<InterviewSchedulingController> _logger;
        private readonly IInterviewService _interviewService;

        public InterviewSchedulingController(ILogger<InterviewSchedulingController> logger, IInterviewService interviewService)
        {
            _logger = logger;
            _interviewService = interviewService;
        }

        //public Task<IActionResult> ScheduleInterview()
        //{
        //    return null;
        //}
    }
}
