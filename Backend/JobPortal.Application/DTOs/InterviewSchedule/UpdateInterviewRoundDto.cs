using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.InterviewSchedule
{
    public class UpdateInterviewRoundDto
    {
        [Required(ErrorMessage = "IdIsRequired")]
        public int Id { get; set; }

        [Required(ErrorMessage = "IntViewerIdIsRequired")]
        public int InterviewerId { get; set; }

        public DateTime? InterviewStart { get; set; }

        public DateTime? InterviewEnd { get; set; }

        public string? InterviewDetails { get; set; }
        
        public int StatusCodeId { get; set; }
    }
}
