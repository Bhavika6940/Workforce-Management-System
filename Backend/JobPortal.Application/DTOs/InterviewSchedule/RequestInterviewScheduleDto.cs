using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.InterviewSchedule
{
    public class RequestInterviewScheduleDto
    {
        [Required(ErrorMessage = "IdIsRequired")]
        public int Id { get; set; }

        [Required(ErrorMessage = "IntRoundIsRequired")]
        public int InterviewRoundNumber { get; set; }
    }
}