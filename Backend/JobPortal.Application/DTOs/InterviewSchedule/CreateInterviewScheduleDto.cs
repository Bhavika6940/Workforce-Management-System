using JobPortal.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.Interview
{
    public class CreateInterviewScheduleDto
    {
        [Required(ErrorMessage = "AppIdIsRequired")]
        public int ApplicantId { get; set; }

        [Required(ErrorMessage = "JobIdIsRequired")]
        public int JobId { get; set; }

        [Required(ErrorMessage = "IntViewerIdIsRequired")]
        public int InterviewerId { get; set; }

        [Required(ErrorMessage = "IntDateTimeRequired")]
        public DateTime InterviewStart { get; set; }

        [Required(ErrorMessage = "IntDateTimeRequired")]
        public DateTime InterviewEnd { get; set; }

        public string? InterviewDetails { get; set; }
        
        public int StatusCodeId { get; set; } = InterviewRoundCodes.Pending;
    }
}
