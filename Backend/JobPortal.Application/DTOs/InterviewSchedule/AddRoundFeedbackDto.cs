using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.InterviewSchedule
{
    public class AddRoundFeedbackDto
    {
        [Required(ErrorMessage = "AppIdIsRequired")]
        public int ApplicantId { get; set; }

        [Required(ErrorMessage = "JobIdIsRequired")]
        public int JobId { get; set; }

        [Required(ErrorMessage = "IntRoundIsRequired")]
        public int InterviewRoundNumber { get; set; }

        [Required(ErrorMessage = "FeedbackIsRequired")]
        [StringLength(500, ErrorMessage = "AppFirstNameLengthInvalid")]
        public string Feedback { get; set; } = string.Empty;

        [Required(ErrorMessage = "RatingIsRequired")]
        public int Rating { get; set; }
    }
}
