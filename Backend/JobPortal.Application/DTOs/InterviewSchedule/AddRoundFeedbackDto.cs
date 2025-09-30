using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs.InterviewSchedule
{
    public class AddRoundFeedbackDto
    {
        [Required(ErrorMessage = "IdIsRequired")]
        public int Id { get; set; }

        [Required(ErrorMessage = "FeedbackIsRequired")]
        [StringLength(500, ErrorMessage = "AppFirstNameLengthInvalid")]
        public string Feedback { get; set; } = string.Empty;

        [Required(ErrorMessage = "RatingIsRequired")]
        public int Rating { get; set; }
    }
}
