using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.InterviewSchedule
{
    public class RequestInterviewScheduleDto
    {
        [Required(ErrorMessage = "AppIdIsRequired")]
        public int ApplicantId { get; set; }

        [Required(ErrorMessage = "JobIdIsRequired")]
        public int JobId { get; set; }
    }
}
