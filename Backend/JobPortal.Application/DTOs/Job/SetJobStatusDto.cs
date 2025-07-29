using System.ComponentModel.DataAnnotations;

namespace JobPortal.Application.DTOs
{
    public class SetJobStatusDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "JobCodeIsRequired")]
        [StringLength(50, ErrorMessage = "JobCodeLengthInvalid")]
        public string JobCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "JobStatusIdIsRequired")]
        public int StatusId { get; set; }

        [Required(ErrorMessage = "JobStatusTypeIsRequired")]
        public string StatusCodeType { get; set; } = string.Empty;
    }
}